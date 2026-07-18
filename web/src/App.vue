<template>
  <nav>
    <RouterLink to="/">Queue</RouterLink>
    <RouterLink to="/stats">Stats</RouterLink>
  </nav>
  <main>
    <RouterView />
  </main>
</template>

<style>
* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: system-ui, sans-serif; font-size: 14px; color: #1a1a1a; background: #f5f5f5; }
nav { display: flex; gap: 16px; padding: 12px 24px; background: #fff; border-bottom: 1px solid #e0e0e0; }
nav a { text-decoration: none; color: #555; font-weight: 500; }
nav a.router-link-active { color: #0070f3; }
main { padding: 24px; max-width: 1100px; margin: 0 auto; }
</style>
