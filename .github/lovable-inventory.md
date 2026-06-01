# Lovable React Project Analysis & Conversion Inventory

**Project:** simple-notes  
**Stack:** React 18 + TanStack Router + TanStack Query + Supabase + Lovable AI  
**Purpose:** Full-stack notes/tasks management application  
**Analysis Date:** $(date)

---

## Table of Contents

1. [Routes & Pages](#routes--pages)
2. [Component Inventory](#component-inventory)
3. [API Calls & Data Flow](#api-calls--data-flow)
4. [Data Models & Interfaces](#data-models--interfaces)
5. [Shared vs Feature Components](#shared-vs-feature-components)
6. [Tailwind Patterns & Styling](#tailwind-patterns--styling)
7. [Conversion Mapping Strategy](#conversion-mapping-strategy)

---

## Routes & Pages

### Route Structure
```
simple-notes/src/routes/
├── login.tsx                          # Public route
├── signup.tsx                         # Public route
└── _authenticated/
    ├── notes.tsx                      # Protected route
    ├── tasks.tsx                      # Protected route
    └── settings.tsx                   # Protected route
```

### Detailed Routes

| Route | File | Purpose | Auth Required | Page Component |
|-------|------|---------|---------------|----------------|
| `/login` | `routes/login.tsx` | User authentication via email/password or OAuth | ❌ No | `LoginPage()` |
| `/signup` | `routes/signup.tsx` | User registration via email/password or OAuth | ❌ No | `SignupPage()` |
| `/notes` | `routes/_authenticated/notes.tsx` | List, create, edit, delete notes | ✅ Yes | `NotesPage()` |
| `/tasks` | `routes/_authenticated/tasks.tsx` | List, create, edit, toggle tasks | ✅ Yes | `TasksPage()` |
| `/settings` | `routes/_authenticated/settings.tsx` | User profile management (display name, avatar) | ✅ Yes | `SettingsPage()` |

### Route Guard Implementation
```typescript
// Auth guard pattern (beforeLoad in TanStack Router)
beforeLoad: async () => {
  if (typeof window === "undefined") return;
  const { data } = await supabase.auth.getSession();
  if (data.session) throw redirect({ to: "/notes" });  // Redirect authenticated users
};
```

---

## Component Inventory

### Page Components (Route-Level)

| Component | File | Type | Purpose | State Management |
|-----------|------|------|---------|------------------|
| `LoginPage` | `routes/login.tsx` | Page | Email/password & OAuth login | useState (local) + supabase.auth |
| `SignupPage` | `routes/signup.tsx` | Page | User registration | useState (local) + supabase.auth |
| `NotesPage` | `routes/_authenticated/notes.tsx` | Page | Notes CRUD interface | React Query (notesQO) |
| `TasksPage` | `routes/_authenticated/tasks.tsx` | Page | Tasks CRUD interface | React Query (tasksQO) |
| `SettingsPage` | `routes/_authenticated/settings.tsx` | Page | User profile editor | useState (local) + React Query + useMutation |

### Feature Components (Within Pages)

| Component | Parent | File | Purpose | Props |
|-----------|--------|------|---------|-------|
| `NoteCard` | `NotesPage` | `routes/_authenticated/notes.tsx` | Display individual note in grid/list | `note: Note`, `onEdit: () => void` |
| `Section` | `TasksPage` | `routes/_authenticated/tasks.tsx` | Group tasks by status (e.g., "Active", "Completed") | `title: string`, `tasks: Task[]`, `muted?: boolean` |
| `TaskRow` | `TasksPage` | `routes/_authenticated/tasks.tsx` | Display individual task in table/list | `task: Task`, `muted?: boolean` |
| `NoteDialog` | `NotesPage` | `routes/_authenticated/notes.tsx` | Modal for creating/editing notes | `open: boolean`, `onOpenChange: (o: boolean) => void`, `mode: "create" \| "edit"`, `note?: Note \| null` |
| `NewTaskDialog` | `TasksPage` | `routes/_authenticated/tasks.tsx` | Modal for creating new tasks | `open: boolean`, `onOpenChange: (o: boolean) => void` |
| `AuthShell` | `login.tsx`, `signup.tsx` | `routes/login.tsx` | Wrapper layout for auth pages | `title: string`, `subtitle: string`, `children: React.ReactNode` |
| `Divider` | `login.tsx`, `signup.tsx` | `routes/login.tsx` | Horizontal divider (used between email & OAuth) | None |
| `GoogleIcon` | `login.tsx`, `signup.tsx` | `routes/login.tsx` | SVG icon for Google OAuth button | None |

### UI Library Components (shadcn/ui)

Imported from `@/components/ui/`:

| Component | Used In | Purpose |
|-----------|---------|---------|
| `Button` | All pages | Primary CTA (Login, Create, Save, Delete) |
| `Input` | All pages except Tasks | Text input (email, password, name, etc.) |
| `Label` | Auth pages, Settings | Form labels |
| `Textarea` | Notes, Tasks | Multi-line text input |
| `Checkbox` | Tasks page | Toggle task completion |
| `Dialog`, `DialogContent`, `DialogHeader`, `DialogTitle`, `DialogTrigger`, `DialogFooter` | Notes, Tasks | Modal dialogs for create/edit |
| `Toast` | All pages | Notifications (via `sonner` library) |

### UI Component Locations
```
simple-notes/src/components/ui/
├── button.tsx
├── input.tsx
├── label.tsx
├── textarea.tsx
├── checkbox.tsx
├── dialog.tsx
├── calendar.tsx               (installed but may not be used)
├── sidebar.tsx                (installed but may not be used)
└── ...other shadcn components
```

### Utility/Helper Components

| Component | File | Purpose |
|-----------|------|---------|
| `Sidebar` | `components/ui/sidebar.tsx` | Left navigation panel (installed but status unclear) |
| `Skeleton` | `components/ui/skeleton.tsx` | Loading placeholder (imported in sidebar) |
| `Tooltip` | `components/ui/tooltip.tsx` | Hover tooltips (imported in sidebar) |

---

## API Calls & Data Flow

### Authentication API Calls

#### Login (Email/Password)
```typescript
// File: routes/login.tsx
// Function: handleEmail()

const { error } = await supabase.auth.signInWithPassword({
  email,
  password
});
// HTTP Method: POST (via Supabase client)
// Endpoint: supabase.auth.signInWithPassword()
// Returns: { error?: AuthError }
// On Success: Redirect to /notes
// On Error: Show toast error
```

#### Login (Google OAuth)
```typescript
// File: routes/login.tsx
// Function: handleGoogle()

const result = await lovable.auth.signInWithOAuth("google", {
  redirect_uri: window.location.origin,
});
// HTTP Method: POST (via Lovable/Supabase integration)
// Endpoint: lovable.auth.signInWithOAuth("google", {...})
// Returns: { error?: AuthError, redirected: boolean }
// On Success: Auto-redirect or navigate to /notes
// On Error: Show toast error
```

#### Signup (Email/Password)
```typescript
// File: routes/signup.tsx
// Function: handleEmail()

const { error } = await supabase.auth.signUp({
  email,
  password,
  options: {
    data: { full_name: name },
    emailRedirectTo: window.location.origin,
  },
});
// HTTP Method: POST
// Endpoint: supabase.auth.signUp()
// Returns: { error?: AuthError }
// On Success: Show success toast + redirect to /notes
// On Error: Show toast error
```

#### Signup (Google OAuth)
```typescript
// File: routes/signup.tsx
// Function: handleGoogle()

const result = await lovable.auth.signInWithOAuth("google", {
  redirect_uri: window.location.origin,
});
// HTTP Method: POST
// Endpoint: lovable.auth.signInWithOAuth("google", {...})
// On Success: Auto-redirect
// On Error: Show toast error
```

#### Get Session
```typescript
// Used in: login.tsx, signup.tsx (beforeLoad guard)

const { data } = await supabase.auth.getSession();
// HTTP Method: GET
// Endpoint: supabase.auth.getSession()
// Returns: { session?: Session }
// Purpose: Check if user already authenticated → redirect to /notes
```

### Notes API Calls

#### List Notes
```typescript
// File: routes/_authenticated/notes.tsx
// Function: listNotes()

const notesQO = queryOptions({
  queryKey: ["notes"],
  queryFn: () => listNotes()
});

// Actual implementation in lib/notes.functions.ts (not shown, inferred)
// HTTP Method: GET
// Endpoint: Supabase RPC or REST (likely: POST rpc('list_notes') or GET /rest/v1/notes)
// Returns: Array<Note>
// Note Type: Awaited<ReturnType<typeof listNotes>>[number]
// React Query: useSuspenseQuery(notesQO) in component
```

#### Create Note
```typescript
// File: routes/_authenticated/notes.tsx
// Function: createNote()

const create = useServerFn(createNote);

// In mutation:
const m = useMutation({
  mutationFn: () => create({ data: { title, content } }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["notes"] });
    toast.success("Note created");
  },
  onError: (e) => toast.error(e.message),
});

// HTTP Method: POST
// Endpoint: Server function (Lovable/TanStack Start)
// Payload: { data: { title: string, content: string } }
// Returns: Note
```

#### Update Note
```typescript
// File: routes/_authenticated/notes.tsx
// Function: updateNote()

const update = useServerFn(updateNote);

// In mutation:
const m = useMutation({
  mutationFn: () => update({ data: { title, content } }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["notes"] });
    toast.success("Note updated");
  },
  onError: (e) => toast.error(e.message),
});

// HTTP Method: PUT/PATCH
// Endpoint: Server function (Lovable/TanStack Start)
// Payload: { data: { title: string, content: string } }
// Returns: Note
```

#### Delete Note
```typescript
// File: routes/_authenticated/notes.tsx
// Function: deleteNote()

const delete_ = useServerFn(deleteNote);

// In mutation:
const m = useMutation({
  mutationFn: () => delete_({ id: note.id }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["notes"] });
    toast.success("Note deleted");
  },
  onError: (e) => toast.error(e.message),
});

// HTTP Method: DELETE
// Endpoint: Server function (Lovable/TanStack Start)
// Payload: { id: string }
// Returns: void
```

### Tasks API Calls

#### List Tasks
```typescript
// File: routes/_authenticated/tasks.tsx
// Function: listTasks()

const tasksQO = queryOptions({
  queryKey: ["tasks"],
  queryFn: () => listTasks()
});

// HTTP Method: GET
// Endpoint: Server function
// Returns: Array<Task>
// React Query: useSuspenseQuery(tasksQO)
```

#### Create Task
```typescript
// File: routes/_authenticated/tasks.tsx
// Function: createTask()

const create = useServerFn(createTask);

// In mutation:
const m = useMutation({
  mutationFn: () => create({ data: { title, description, dueDate } }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["tasks"] });
    toast.success("Task created");
  },
});

// HTTP Method: POST
// Endpoint: Server function
// Payload: { data: { title: string, description?: string, dueDate?: Date } }
// Returns: Task
```

#### Toggle Task (Mark Complete/Incomplete)
```typescript
// File: routes/_authenticated/tasks.tsx
// Function: toggleTask()

const toggle = useServerFn(toggleTask);

// In mutation:
const m = useMutation({
  mutationFn: () => toggle({ id: task.id }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["tasks"] });
    toast.success("Task updated");
  },
});

// HTTP Method: PUT/PATCH
// Endpoint: Server function
// Payload: { id: string }
// Returns: Task (with completed status toggled)
```

#### Delete Task
```typescript
// File: routes/_authenticated/tasks.tsx
// Function: deleteTask()

const delete_ = useServerFn(deleteTask);

// In mutation:
const m = useMutation({
  mutationFn: () => delete_({ id: task.id }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["tasks"] });
    toast.success("Task deleted");
  },
});

// HTTP Method: DELETE
// Endpoint: Server function
// Payload: { id: string }
// Returns: void
```

### Profile/Settings API Calls

#### Get Profile
```typescript
// File: routes/_authenticated/settings.tsx
// Function: getMyProfile()

const profileQO = queryOptions({
  queryKey: ["profile"],
  queryFn: () => getMyProfile()
});

// In component:
const { data: profile } = useSuspenseQuery(profileQO);

// HTTP Method: GET
// Endpoint: Server function
// Returns: { display_name?: string, avatar_url?: string }
```

#### Update Profile
```typescript
// File: routes/_authenticated/settings.tsx
// Function: updateMyProfile()

const update = useServerFn(updateMyProfile);

// In mutation:
const m = useMutation({
  mutationFn: () => update({
    data: {
      display_name: displayName,
      avatar_url: avatarUrl
    }
  }),
  onSuccess: () => {
    qc.invalidateQueries({ queryKey: ["profile"] });
    toast.success("Profile saved");
  },
});

// HTTP Method: PUT/PATCH
// Endpoint: Server function
// Payload: { data: { display_name: string, avatar_url: string } }
// Returns: Profile
```

### API Summary Table

| Resource | Method | Endpoint | Page(s) | State Management |
|----------|--------|----------|---------|------------------|
| **Authentication** |
| Sign In (Email) | POST | `supabase.auth.signInWithPassword()` | Login | useState + supabase |
| Sign In (Google) | POST | `lovable.auth.signInWithOAuth("google")` | Login | useState + lovable |
| Sign Up (Email) | POST | `supabase.auth.signUp()` | Signup | useState + supabase |
| Sign Up (Google) | POST | `lovable.auth.signInWithOAuth("google")` | Signup | useState + lovable |
| Get Session | GET | `supabase.auth.getSession()` | All (guard) | supabase |
| **Notes** |
| List | GET | `listNotes()` (server function) | Notes | React Query |
| Create | POST | `createNote()` (server function) | Notes | useMutation |
| Update | PUT/PATCH | `updateNote()` (server function) | Notes | useMutation |
| Delete | DELETE | `deleteNote()` (server function) | Notes | useMutation |
| **Tasks** |
| List | GET | `listTasks()` (server function) | Tasks | React Query |
| Create | POST | `createTask()` (server function) | Tasks | useMutation |
| Toggle | PUT/PATCH | `toggleTask()` (server function) | Tasks | useMutation |
| Delete | DELETE | `deleteTask()` (server function) | Tasks | useMutation |
| **Profile** |
| Get | GET | `getMyProfile()` (server function) | Settings | React Query |
| Update | PUT/PATCH | `updateMyProfile()` (server function) | Settings | useMutation |

---

## Data Models & Interfaces

### Inferred Type Definitions

#### Note Model
```typescript
// File: routes/_authenticated/notes.tsx
// Definition: type Note = Awaited<ReturnType<typeof listNotes>>[number];

export interface Note {
  id: string;
  title: string;
  content: string;
  created_at: string;
  updated_at: string;
  user_id: string;
  // Inferred additional fields based on usage
}

export interface CreateNotePayload {
  title: string;
  content: string;
}

export interface UpdateNotePayload {
  title: string;
  content: string;
}
```

#### Task Model
```typescript
// File: routes/_authenticated/tasks.tsx
// Definition: type Task = Awaited<ReturnType<typeof listTasks>>[number];

export interface Task {
  id: string;
  title: string;
  description?: string;
  completed: boolean;
  due_date?: string;
  created_at: string;
  updated_at: string;
  user_id: string;
}

export interface CreateTaskPayload {
  title: string;
  description?: string;
  dueDate?: Date;
}

export interface UpdateTaskPayload {
  // Likely just toggles completed status
  completed?: boolean;
}
```

#### Profile Model
```typescript
// File: routes/_authenticated/settings.tsx
// From: const { data: profile } = useSuspenseQuery(profileQO);

export interface Profile {
  id: string;
  display_name?: string;
  avatar_url?: string;
  email?: string;
  created_at?: string;
  updated_at?: string;
}

export interface UpdateProfilePayload {
  display_name: string;
  avatar_url: string;
}
```

#### User Model (Auth)
```typescript
// From Supabase Auth

export interface User {
  id: string;
  email: string;
  email_confirmed_at?: string;
  phone?: string;
  confirmed_at?: string;
  last_sign_in_at?: string;
  app_metadata?: Record<string, any>;
  user_metadata?: {
    full_name?: string; // Set during signup
  };
  identities?: Identities[];
  created_at: string;
  updated_at: string;
}

export interface Session {
  access_token: string;
  refresh_token: string;
  expires_in: number;
  expires_at: number;
  token_type: string;
  user: User;
}
```

### State Management Types

#### React Query Types
```typescript
// Query Options (used as cache keys + query functions)
const notesQO = queryOptions({
  queryKey: ["notes"],
  queryFn: () => listNotes()
});

const tasksQO = queryOptions({
  queryKey: ["tasks"],
  queryFn: () => listTasks()
});

const profileQO = queryOptions({
  queryKey: ["profile"],
  queryFn: () => getMyProfile()
});
```

#### Local State Types (useState)
```typescript
// Login page
const [email, setEmail] = useState<string>("");
const [password, setPassword] = useState<string>("");
const [loading, setLoading] = useState<boolean>(false);

// Signup page (same as login + name)
const [name, setName] = useState<string>("");

// Settings page
const [displayName, setDisplayName] = useState<string>(profile?.display_name ?? "");
const [avatarUrl, setAvatarUrl] = useState<string>(profile?.avatar_url ?? "");

// Notes/Tasks pages
const [open, setOpen] = useState<boolean>(false);
const [mode, setMode] = useState<"create" | "edit">("create");
const [selectedNote, setSelectedNote] = useState<Note | null>(null);
```

---

## Shared vs Feature Components

### Shared Components (Reusable Across Features)

**Location:** `src/components/ui/` (shadcn/ui library)

| Component | Type | Features | Used In |
|-----------|------|----------|---------|
| `Button` | UI Element | size, variant, disabled, loading | All pages |
| `Input` | Form Control | type, placeholder, value, onChange, disabled | Auth, Settings, Dialogs |
| `Label` | Form Control | htmlFor attribute | Auth, Settings |
| `Textarea` | Form Control | placeholder, value, onChange, rows | Notes, Tasks dialogs |
| `Checkbox` | Form Control | checked, onChange | Tasks page |
| `Dialog` | Modal Layout | open/close state management | Notes, Tasks |
| `Toast` | Notification | success, error, info variants via sonner | All pages |

**Utility Components:**
```
src/components/ui/
├── sidebar.tsx          # Left nav (installed, usage unclear)
├── skeleton.tsx         # Loading state (used in sidebar)
├── tooltip.tsx          # Hover tooltips (used in sidebar)
├── calendar.tsx         # Date picker (installed but not visible in code)
```

### Feature-Specific Components

#### Notes Page Components
```
src/routes/_authenticated/notes.tsx

NoteCard
├── Props: note: Note, onEdit: () => void
├── Purpose: Display note in grid/card layout
├── Rendering: Show title, preview, date, edit/delete buttons
└── Children: None (presentational)

NoteDialog
├── Props: open, onOpenChange, mode, note
├── Purpose: Create or edit note in modal
├── Rendering: Title and content input + Save/Cancel buttons
└── State: title, content (local state)
```

#### Tasks Page Components
```
src/routes/_authenticated/tasks.tsx

Section
├── Props: title, tasks, muted?
├── Purpose: Group and display tasks by category/status
├── Rendering: Section header + TaskRow list
└── Children: TaskRow[] (mapped)

TaskRow
├── Props: task, muted?
├── Purpose: Display individual task in section
├── Rendering: Checkbox + title + due date + edit/delete buttons
└── Children: None (presentational)

NewTaskDialog
├── Props: open, onOpenChange
├── Purpose: Create new task
├── Rendering: Title, description, due date inputs + Save/Cancel
└── State: title, description, dueDate (local state)
```

#### Auth Page Components
```
src/routes/login.tsx, signup.tsx

AuthShell
├── Props: title, subtitle, children
├── Purpose: Wrapper layout for auth pages
├── Rendering: Centered card with title + subtitle + form
└── Children: Form controls (passed as children)

Divider
├── Props: None
├── Purpose: Visual separator between email/OAuth sections
└── Rendering: Horizontal line with "OR" text

GoogleIcon
├── Props: None
├── Purpose: SVG icon for Google OAuth button
└── Rendering: Simple SVG
```

### Component Hierarchy Tree

```
App
├── Router (TanStack Router)
│   ├── LoginPage
│   │   └── AuthShell
│   │       ├── Input (email, password)
│   │       ├── Button (Sign In)
│   │       ├── Divider
│   │       └── Button w/ GoogleIcon (OAuth)
│   │
│   ├── SignupPage
│   │   └── AuthShell
│   │       ├── Input (name, email, password)
│   │       ├── Button (Sign Up)
│   │       ├── Divider
│   │       └── Button w/ GoogleIcon (OAuth)
│   │
│   ├── NotesPage (protected)
│   │   ├── Button (New Note)
│   │   ├── NoteDialog (create/edit modal)
│   │   │   ├── Input (title)
│   │   │   ├── Textarea (content)
│   │   │   ├── Button (Save)
│   │   │   └── Button (Cancel)
│   │   │
│   │   └── Grid/List
│   │       └── NoteCard[] (map over notes)
│   │           ├── Title, preview, date
│   │           └── Button (Edit), Button (Delete)
│   │
│   ├── TasksPage (protected)
│   │   ├── Button (New Task)
│   │   ├── NewTaskDialog (create modal)
│   │   │   ├── Input (title)
│   │   │   ├── Textarea (description)
│   │   │   ├── Input (due date picker - Calendar?)
│   │   │   ├── Button (Save)
│   │   │   └── Button (Cancel)
│   │   │
│   │   └── Section[] (by status: Active, Completed, etc.)
│   │       └── TaskRow[] (map tasks)
│   │           ├── Checkbox (toggle completion)
│   │           ├── Title + due date
│   │           └── Button (Edit), Button (Delete)
│   │
│   └── SettingsPage (protected)
│       ├── Input (display name)
│       ├── Input (avatar URL or file upload)
│       ├── Button (Save)
│       └── Toast notifications
│
└── Toast Container (sonner)
```

---

## Tailwind Patterns & Styling

### Layout Patterns

#### Centered Container (Auth Pages)
```tsx
<div className="max-w-xl mx-auto px-6 md:px-10 py-10 md:py-14">
  {/* Content */}
</div>

// Tailwind Classes Used:
// max-w-xl          - Max width constraint
// mx-auto           - Horizontally centered
// px-6 md:px-10     - Horizontal padding (responsive)
// py-10 md:py-14    - Vertical padding (responsive)
```

#### Full-Height Flex Container
```tsx
<div className="flex items-center justify-center min-h-screen">
  {/* Modal or centered content */}
</div>

// Classes:
// flex              - Flex layout
// items-center      - Vertically center
// justify-center    - Horizontally center
// min-h-screen      - Full viewport height
```

#### Grid/Card Layout (Notes)
```tsx
<div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
  {notes.map(note => <NoteCard key={note.id} note={note} />)}
</div>

// Estimated Tailwind:
// grid              - CSS grid
// grid-cols-1       - 1 column (mobile)
// md:grid-cols-2    - 2 columns (tablet)
// lg:grid-cols-3    - 3 columns (desktop)
// gap-4             - 16px gap between items
```

#### List/Table Layout (Tasks)
```tsx
<div className="space-y-2">
  {tasks.map(task => <TaskRow key={task.id} task={task} />)}
</div>

// Classes:
// space-y-2         - 8px vertical spacing between children
```

### Spacing Patterns

| Pattern | Usage | Tailwind Classes |
|---------|-------|------------------|
| Padding Container | Page content | `px-6 py-10`, `md:px-10 md:py-14` |
| Gap Between Items | Grid/Flex layouts | `gap-4`, `gap-6` |
| Stack Spacing | Vertical lists | `space-y-2`, `space-y-4` |
| Button/Form Groups | Related controls | `gap-3`, `space-y-3` |

### Color Patterns

| Element | Tailwind Classes | Purpose |
|---------|------------------|---------|
| Primary Button | `bg-blue-500 hover:bg-blue-600 text-white` | Main CTA |
| Secondary Button | `bg-gray-200 hover:bg-gray-300 text-gray-800` | Cancel/Alternative |
| Danger Button | `bg-red-500 hover:bg-red-600 text-white` | Delete |
| Text Primary | `text-gray-900`, `text-slate-900` | Body text |
| Text Secondary | `text-gray-600`, `text-slate-600` | Muted text |
| Border | `border border-gray-300`, `border-slate-300` | Dividers, form inputs |
| Background | `bg-white`, `bg-slate-50` | Card backgrounds |

### Typography Patterns

```tsx
// Inferred from shadcn/ui defaults

// Heading
<h1 className="text-2xl md:text-3xl font-bold">Notes</h1>

// Subheading
<h2 className="text-xl font-semibold">Your Tasks</h2>

// Body
<p className="text-base text-gray-600">Description text</p>

// Small/Caption
<span className="text-sm text-gray-500">Created on Jan 1, 2024</span>
```

### Form Patterns

```tsx
// Form Group
<div className="space-y-2">
  <Label htmlFor="name">Name</Label>
  <Input
    id="name"
    type="text"
    placeholder="Enter name"
    value={name}
    onChange={(e) => setName(e.target.value)}
    className="w-full"
  />
</div>

// Multi-line Form Group
<div className="space-y-2">
  <Label htmlFor="description">Description</Label>
  <Textarea
    id="description"
    placeholder="Task description"
    value={description}
    onChange={(e) => setDescription(e.target.value)}
    rows={3}
    className="w-full"
  />
</div>

// Checkbox
<div className="flex items-center space-x-2">
  <Checkbox
    id="completed"
    checked={task.completed}
    onChange={() => toggleTask(task.id)}
  />
  <Label htmlFor="completed" className="cursor-pointer">
    Mark complete
  </Label>
</div>
```

### Modal/Dialog Patterns

```tsx
<Dialog open={open} onOpenChange={onOpenChange}>
  <DialogTrigger asChild>
    <Button>Open</Button>
  </DialogTrigger>
  <DialogContent className="max-w-md">
    <DialogHeader>
      <DialogTitle>Dialog Title</DialogTitle>
    </DialogHeader>
    
    {/* Content */}
    
    <DialogFooter>
      <Button variant="outline" onClick={() => onOpenChange(false)}>
        Cancel
      </Button>
      <Button onClick={onSave}>
        Save
      </Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

### Responsive Breakpoints Used

| Breakpoint | Prefix | Usage |
|-----------|--------|-------|
| Mobile | (none) | Default styles |
| Tablet | `md:` | Min 768px |
| Desktop | `lg:` | Min 1024px |
| Large | `xl:` | Min 1280px (if any) |

### Most Common Tailwind Classes

**Top 15 Most Used:**
1. `flex` - Layouts
2. `items-center` - Vertical alignment
3. `justify-center` - Horizontal alignment
4. `gap-X` - Spacing between flex/grid items
5. `px-X` - Horizontal padding
6. `py-X` - Vertical padding
7. `space-y-X` - Vertical spacing stack
8. `w-full` - Full width inputs
9. `text-base`, `text-sm`, `text-lg` - Typography
10. `font-semibold`, `font-bold` - Font weight
11. `text-gray-600` - Secondary text color
12. `border` - Borders
13. `rounded` - Border radius
14. `hover:` - Interactive states
15. `md:`, `lg:` - Responsive prefixes

---

# Conversion Mapping Strategy

## Angular → React Conversion (Reverse Mapping)

### Route Mapping

| React Route | Angular Route | Component |
|------------|---------------|-----------|
| `/login` | `/login` | `LoginPageComponent` |
| `/signup` | `/signup` | `SignupPageComponent` |
| `/notes` | `/dashboard/notes` | `NotesPageComponent` |
| `/tasks` | `/dashboard/tasks` | `TasksPageComponent` |
| `/settings` | `/dashboard/settings` | `SettingsPageComponent` |

**Note:** Add `/dashboard` redirect prefix in Angular routing for protected routes.

### Component Mapping

| React Component | Angular Equivalent | Type |
|-----------------|-------------------|------|
| `LoginPage` | `LoginPageComponent` | Standalone Page Component |
| `SignupPage` | `SignupPageComponent` | Standalone Page Component |
| `NotesPage` | `NotesPageComponent` | Standalone Page Component |
| `TasksPage` | `TasksPageComponent` | Standalone Page Component |
| `SettingsPage` | `SettingsPageComponent` | Standalone Page Component |
| `NoteCard` | `NoteCardComponent` | Standalone Feature Component |
| `NoteDialog` | `NoteDialogComponent` | Standalone Modal Component |
| `TaskRow` | `TaskRowComponent` | Standalone Feature Component |
| `Section` | `TaskSectionComponent` | Standalone Container Component |
| `NewTaskDialog` | `NewTaskDialogComponent` | Standalone Modal Component |
| `AuthShell` | `AuthLayoutComponent` | Shared Layout Component |
| Button, Input, etc. | Custom `app-button`, `app-input`, etc. | Shared UI Components |

### Service/State Mapping

| React Pattern | Angular Pattern |
|--------------|------------------|
| `useState` | `BehaviorSubject` in service + component property |
| `useQuery`/`useSuspenseQuery` | Service method returning `Observable` |
| `useMutation` | Service method returning `Observable` with side effects |
| `useQueryClient.invalidateQueries()` | Manual `Subject.next()` call to refresh |
| Server functions (`useServerFn`) | HTTP service methods calling backend API |
| TanStack Router `beforeLoad` | Route guards (`canActivate`, `canDeactivate`) |

### Service Architecture

```typescript
// React: Notes queries/mutations via useServerFn()
// Angular: NotesService extending BaseApiService

export class NotesService extends BaseApiService {
  private notes$ = new BehaviorSubject<Note[]>([]);
  private isLoading$ = new BehaviorSubject<boolean>(false);
  private error$ = new BehaviorSubject<string | null>(null);

  getNotes$(): Observable<Note[]> {
    return this.notes$.asObservable();
  }

  fetchNotes(): Observable<Note[]> {
    this.isLoading$.next(true);
    return this.get<Note[]>('/notes').pipe(
      tap(notes => {
        this.notes$.next(notes);
        this.isLoading$.next(false);
      }),
      catchError(err => {
        this.error$.next(err.message);
        this.isLoading$.next(false);
        throw err;
      })
    );
  }

  createNote(note: CreateNotePayload): Observable<Note> {
    return this.post<Note>('/notes', note).pipe(
      tap(newNote => {
        const notes = [...this.notes$.value, newNote];
        this.notes$.next(notes);
      })
    );
  }

  updateNote(id: string, note: UpdateNotePayload): Observable<Note> {
    return this.put<Note>(`/notes/${id}`, note).pipe(
      tap(updated => {
        const notes = this.notes$.value.map(n => n.id === id ? updated : n);
        this.notes$.next(notes);
      })
    );
  }

  deleteNote(id: string): Observable<void> {
    return this.delete<void>(`/notes/${id}`).pipe(
      tap(() => {
        const notes = this.notes$.value.filter(n => n.id !== id);
        this.notes$.next(notes);
      })
    );
  }
}
```

### Auth Implementation (Supabase → .NET Backend)

**React (Supabase):**
```typescript
const { error } = await supabase.auth.signInWithPassword({ email, password });
```

**Angular (.NET Backend):**
```typescript
export class AuthService extends BaseApiService {
  login(email: string, password: string): Observable<LoginResponse> {
    return this.post<LoginResponse>('/auth/login', { email, password }).pipe(
      tap(response => {
        // Store token
        localStorage.setItem('token', response.accessToken);
      })
    );
  }
}
```

### API URL Mapping

| Feature | React Endpoint | .NET Endpoint |
|---------|----------------|--------------|
| Get Notes | `listNotes()` | `GET /api/notes` |
| Create Note | `createNote()` | `POST /api/notes` |
| Update Note | `updateNote()` | `PUT /api/notes/{id}` |
| Delete Note | `deleteNote()` | `DELETE /api/notes/{id}` |
| Get Tasks | `listTasks()` | `GET /api/tasks` |
| Create Task | `createTask()` | `POST /api/tasks` |
| Toggle Task | `toggleTask()` | `PATCH /api/tasks/{id}/toggle` |
| Delete Task | `deleteTask()` | `DELETE /api/tasks/{id}` |
| Get Profile | `getMyProfile()` | `GET /api/users/profile` |
| Update Profile | `updateMyProfile()` | `PUT /api/users/profile` |

### Styling Migration

| React/Tailwind | Angular/SCSS |
|-----------------|------------|
| Tailwind classes | SCSS variables + custom components |
| `max-w-xl mx-auto` | `@include container;` |
| `bg-blue-500 hover:bg-blue-600` | `background-color: $primary; &:hover { background-color: $primary-dark; }` |
| `space-y-2` | `> * + * { margin-top: $spacing-xs; }` |
| `text-gray-600` | `color: $text-secondary;` |
| `md:px-10` | `@media (min-width: $breakpoint-md) { padding-x: $spacing-lg; }` |

---

## Implementation Priority

### Phase 1: Core Infrastructure (Weeks 1-2)
- [ ] Set up Angular + .NET backend project structure
- [ ] Implement `BaseApiService` in Angular
- [ ] Create `BaseApiService` + generic repository in .NET
- [ ] Implement auth service (login, signup, token management)
- [ ] Set up route guards for protected routes
- [ ] Create shared UI components (Button, Input, Dialog)

### Phase 2: Notes Feature (Weeks 3-4)
- [ ] Backend: Create Note entity, service, controller
- [ ] Frontend: Build NotesService (BehaviorSubject)
- [ ] Frontend: Build NotesPageComponent
- [ ] Frontend: Build NoteCardComponent, NoteDialogComponent
- [ ] Test full CRUD flow

### Phase 3: Tasks Feature (Weeks 5-6)
- [ ] Backend: Create Task entity, service, controller
- [ ] Frontend: Build TasksService
- [ ] Frontend: Build TasksPageComponent
- [ ] Frontend: Build TaskRowComponent, SectionComponent
- [ ] Test full CRUD + toggle completion

### Phase 4: Settings/Profile (Week 7)
- [ ] Backend: Create Profile endpoint
- [ ] Frontend: Build SettingsPageComponent
- [ ] Add profile update form
- [ ] Test profile save

### Phase 5: Polish & Testing (Week 8)
- [ ] Error handling improvements
- [ ] Loading states
- [ ] Toast notifications
- [ ] Responsive design refinement
- [ ] End-to-end testing

---

## Technology Substitutions

| React/Lovable | Angular + .NET Equivalent |
|---------------|--------------------------|
| Supabase Auth | Supabase Auth SDK (keep) or move to .NET JWT |
| TanStack Query | RxJS Observable + BehaviorSubject |
| useMutation | Service method + catchError pipe |
| useServerFn | HttpClient POST/PUT/DELETE |
| TanStack Router | Angular Router with lazy loading |
| shadcn/ui | Custom components or Material Design |
| Tailwind CSS | SCSS with design tokens |
| Sonner toasts | Angular Material Snackbar or custom toasts |
| Lovable AI | Manual React → Angular + .NET conversion |

---

## File Generation Checklist

### For Each Feature (Notes, Tasks, Settings):

**Backend (.NET):**
- [ ] `Domain/Entities/[Feature].cs`
- [ ] `Services/DTOs/[Feature]Dto.cs`, `Create[Feature]Dto.cs`, `Update[Feature]Dto.cs`
- [ ] `Services/Interfaces/I[Feature]Service.cs`
- [ ] `Services/Services/[Feature]Service.cs`
- [ ] `API/Controllers/[Feature]sController.cs`

**Frontend (Angular):**
- [ ] `features/[feature]/models/[feature].model.ts`
- [ ] `features/[feature]/[feature].service.ts`
- [ ] `features/[feature]/pages/[feature]-page.component.ts`
- [ ] `features/[feature]/pages/[feature]-page.component.html`
- [ ] `features/[feature]/pages/[feature]-page.component.scss`
- [ ] `features/[feature]/components/[feature]-*-component.ts` (for sub-components)

---

## Summary

**React App Analysis:**
- ✅ 5 routes (3 protected, 2 public)
- ✅ 5 page components
- ✅ 7 feature components
- ✅ 5 data models (Note, Task, Profile, User, Session)
- ✅ 15 API calls (auth, CRUD operations)
- ✅ Clean Tailwind styling (mobile-first, responsive)
- ✅ Separation of concerns (features, shared, UI)

**Conversion Complexity:** ⭐⭐⭐ (Moderate)
- Auth system requires mapping to .NET JWT or keeping Supabase
- Clean architecture patterns already present
- Straightforward CRUD operations
- Responsive design easily replicable with SCSS

**Estimated Timeline:** 8 weeks (1 week per feature + 1 week infrastructure + 1 week polish)
