# learning-github-work

## 📌 Présentation du projet

Ce repository est consacré à mon apprentissage pratique du DevOps, de l'intégration continue (CI) et du déploiement continu (CD) à travers GitHub Actions.

Il constitue un environnement d'expérimentation permettant de comprendre, de concevoir et de configurer des pipelines d'automatisation appliqués au développement logiciel.

L'objectif principal n'est pas le développement de l'application elle-même, mais la compréhension et l'automatisation de son cycle de développement.

## 🎯 Objectifs pédagogiques

- Comprendre les principes du CI/CD.
- Concevoir des workflows avec GitHub Actions.
- Comprendre le fonctionnement des jobs, steps et runners.
- Configurer les événements déclencheurs des workflows.
- Automatiser l'installation des dépendances.
- Automatiser l'exécution des tests.
- Automatiser la compilation d'une application.
- Comprendre la communication entre différents jobs.
- Apprendre à gérer les artifacts, les inputs et les outputs.
- Comprendre la gestion sécurisée des variables et des secrets.

## 🛠️ Technologies et outils

| Git | Gestion de versions |
| GitHub | Hébergement du code source |
| GitHub Actions | Automatisation des workflows CI/CD |
| YAML | Configuration des pipelines |
| React | Application support |
| Node.js / npm | Gestion des dépendances |
| Vite | Développement et compilation |

## ⚙️ Pipeline CI — fonctionnement cible

Le pipeline d'intégration continue vise à automatiser les différentes étapes de validation d'une application.

```mermaid
flowchart TD
    A[Push ou Pull Request] --> B[Déclenchement du workflow]
    B --> C[Initialisation du runner]
    C --> D[Récupération du code source]
    D --> E[Installation des dépendances]
    E --> F[Exécution des tests]
    F --> G{Tests réussis ?}
    G -->|Oui| H[Build de l'application]
    G -->|Non| I[Échec du pipeline]
    H --> J[Validation du pipeline]
```

## 💻 Exécution en local

### Cloner le repository

```bash
git clone https://github.com/okbah025/learning-github-work.git
cd learning-github-work
```

### Installer les dépendances

```bash
npm ci
```

### Démarrer l'application

```bash
npm run dev
```

### Exécuter les tests

```bash
npm run test
```

### Compiler l'application

```bash
npm run build
```

## 📈 Perspectives d'évolution

- Intégration de Docker dans les pipelines.
- Automatisation de la construction des images Docker.
- Publication automatique des images sur Docker Hub.
- Automatisation du déploiement sur AWS EC2.
- Intégration d'outils d'analyse de sécurité.
- Analyse des vulnérabilités des dépendances.
- Intégration de Kubernetes.
- Approfondissement des pratiques DevSecOps.

## 📚 Documentation

- [GitHub Actions](https://docs.github.com/en/actions)
- [Vitest](https://vitest.dev/)
- [Docker](https://docs.docker.com/)
- [Kubernetes](https://kubernetes.io/docs/)

## 👩‍💻 À propos de l'auteure

**Oumou Bah**

Étudiante en troisième année de Licence Informatique à l'Université Sorbonne Paris Nord.

Passionnée par les systèmes informatiques, l'automatisation, le Cloud, le DevOps et la cybersécurité.

Ce repository s'inscrit dans mon parcours de formation personnelle vers le métier d'ingénieure DevSecOps.

- GitHub : [okbah025](https://github.com/okbah025)

---

Projet personnel d'apprentissage — Depuis 2026.

Statut : En cours d'évolution.
