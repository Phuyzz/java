export default function Home() {
  return (
    <main style={{ padding: 24 }}>
      <h1>MathBridge</h1>
      <p>Welcome. API at <code>/api</code>.</p>
      <ul>
        <li><a href="/dashboard/student">Student Dashboard</a></li>
        <li><a href="/dashboard/tutor">Tutor Dashboard</a></li>
        <li><a href="/dashboard/admin">Admin Dashboard</a></li>
      </ul>
    </main>
  );
}
