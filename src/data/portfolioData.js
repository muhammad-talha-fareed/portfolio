const source = 'https://github.com/muhammad-talha-fareed/portfolio/tree/main/projects';

export const personalData = {
  name: 'Muhammad Talha Fareed',
  title: 'Software Engineering Student',
  bio: 'I build desktop and web apps in C# and SQL Server, and I like knowing how things work down to the logic gate.',
  location: 'Lahore, Pakistan',
  github: 'https://github.com/muhammad-talha-fareed',
  linkedin: 'https://www.linkedin.com/in/talha-farid-9a4579395',
  issues: 'https://github.com/muhammad-talha-fareed/portfolio/issues/new',
};

export const educationData = {
  university: 'University of Engineering & Technology (UET), Lahore',
  degree: 'Bachelor of Science in Software Engineering',
  years: 'Batch 2025',
};

export const projectsData = [
  {
    id: 'chatnova',
    image: '/projects/chatnova.webp',
    title: 'ChatNova',
    category: 'Desktop',
    status: 'Complete',
    summary: 'A native Windows chat app with private and group messaging, reactions, pinned messages, images and voice notes.',
    description:
      'Built by a team of four for our OOP and database courses. Forms never touch SQL: they call services, and services go through one data access class. New messages arrive by polling every three seconds.',
    tech: ['C#', 'WinForms', 'SQL Server', 'ADO.NET', 'BCrypt', 'NAudio'],
    highlights: ['Layered design: forms, services, data access', '14 tables, 4 triggers and a stored procedure', 'BCrypt password hashing and parameterized queries', 'Analytics screen that refreshes every 30 seconds'],
    github: `${source}/chatnova`,
    icon: 'MessageSquare',
  },
  {
    id: 'campuslink',
    image: '/projects/campuslink.svg',
    title: 'CampusLink',
    category: 'Web',
    status: 'In progress, stage 1',
    summary: 'A campus web app. The first stage covers sign-in, roles and user management.',
    description:
      'An ASP.NET Core MVC app split into Domain, Application, Infrastructure and Web projects. It compiles cleanly; end-to-end testing is next.',
    tech: ['ASP.NET Core', '.NET 10', 'EF Core', 'Identity', 'SQL Server'],
    highlights: ['Roles for admins, IT staff, faculty and students', 'User creation and role assignment in one transaction', 'Search by name or email', 'A small API endpoint for the signed-in user'],
    github: `${source}/campuslink`,
    icon: 'Globe',
  },
  {
    id: 'water-level-indicator',
    simulator: true,
    image: '/projects/water-level-indicator.webp',
    title: 'Water Level Indicator',
    category: 'Hardware',
    status: 'Complete',
    summary: 'A breadboard circuit that reads four water levels and answers with LEDs and a buzzer. No microcontroller.',
    description:
      'A digital logic design lab project by a team of four. Wire probes feed a 74HC04 inverter, and a ULN2003A driver switches the LEDs and buzzer. Move the slider below to run its truth table.',
    tech: ['74HC04', 'ULN2003A', 'Digital logic'],
    highlights: ['Four detection levels', 'Passed all 6 lab tests', 'Runs on a 9V battery'],
    github: `${source}/water-level-indicator`,
    icon: 'Cpu',
  },
  {
    id: 'lost-item-finder',
    image: '/projects/lost-item-finder.svg',
    title: 'Lost Item Finder',
    category: 'Web',
    status: 'Specification',
    summary: 'A lost and found platform for one university that pairs reports with a score anyone can check by hand.',
    description:
      'A requirements specification written by a team of five in semester 3. An administrator verifies the owner before any item is handed over. There is no code yet.',
    tech: ['Requirements', 'System design', 'Rule-based matching'],
    highlights: ['11 functional and 8 non-functional requirements', 'Match score out of 100 across five fields', 'Every administrator decision is logged'],
    github: `${source}/lost-item-finder`,
    icon: 'Layout',
  },
  {
    id: 'visa-planner',
    image: '/projects/visa-planner.svg',
    title: 'Visa Planner',
    category: 'Python',
    status: 'Complete',
    summary: 'A command-line program that scores an applicant profile for five countries.',
    description:
      'It collects education, work and finances, then scores the profile for Canada, Australia, Germany, the UK and the UAE. The rules are simplified for coursework and are not immigration advice.',
    tech: ['Python', 'Command line'],
    highlights: ['Country-by-country point rules', 'Financial planning and growth simulation', 'Document checklist and application timeline'],
    github: `${source}/visa-planner`,
    icon: 'Terminal',
  },
  {
    id: 'proapply',
    image: '/projects/proapply.svg',
    title: 'ProApply',
    category: 'Web',
    status: 'Front-end prototype',
    summary: 'My first multi-page website: a study-abroad portal with university, scholarship and application pages.',
    description:
      'A static prototype that uses sample data. It has no server and no affiliation with the universities it lists.',
    tech: ['HTML', 'CSS', 'JavaScript', 'Bootstrap'],
    highlights: ['University and scholarship pages', 'Application form and dashboard', 'Responsive layout'],
    github: `${source}/proapply`,
    icon: 'Layout',
  },
];

export const skillsMatrix = [
  { category: 'Languages', skills: ['C#', 'SQL', 'Python', 'JavaScript', 'HTML', 'CSS'] },
  { category: 'Frameworks and data', skills: ['ASP.NET Core', 'Windows Forms', 'EF Core', 'ADO.NET', 'SQL Server', 'Bootstrap'] },
  { category: 'Core concepts', skills: ['Object-oriented design', 'Layered architecture', 'Database design', 'Digital logic'] },
  { category: 'Tools', skills: ['Git and GitHub', 'Visual Studio', 'VS Code', 'Cisco Packet Tracer'] },
];
