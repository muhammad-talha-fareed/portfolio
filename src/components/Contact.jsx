import React from 'react';
import { Github, Linkedin, MessageSquare } from 'lucide-react';
import { personalData } from '../data/portfolioData';
import SectionHeader from './SectionHeader';
import Reveal from './Reveal';

export default function Contact() {
  return (
    <section id="contact" className="py-12 md:py-16 bg-[#0e1117]" aria-labelledby="contact-heading">
      <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
        <SectionHeader
          title={<span id="contact-heading">Contact</span>}
          description="GitHub is the best place to reach me. Open an issue and I'll see it."
        />
        <Reveal className="flex flex-wrap gap-3">
          <a
            href={personalData.issues}
            target="_blank"
            rel="noreferrer"
            className="inline-flex items-center gap-2 px-4 py-3 rounded-lg bg-[#1f6feb] hover:bg-[#1a5fcc] text-white text-sm font-semibold transition-colors"
          >
            <MessageSquare className="w-4 h-4" aria-hidden="true" />
            Open an issue
          </a>
          <a
            href={personalData.github}
            target="_blank"
            rel="noreferrer"
            className="inline-flex items-center gap-2 px-4 py-3 rounded-lg border border-dev-borderStrong text-sm font-semibold text-dev-text hover:bg-dev-elevated transition-colors"
          >
            <Github className="w-4 h-4" aria-hidden="true" />
            GitHub profile
          </a>
          <a
            href={personalData.linkedin}
            target="_blank"
            rel="noreferrer"
            className="inline-flex items-center gap-2 px-4 py-3 rounded-lg border border-dev-borderStrong text-sm font-semibold text-dev-text hover:bg-dev-elevated transition-colors"
          >
            <Linkedin className="w-4 h-4" aria-hidden="true" />
            LinkedIn profile
          </a>
        </Reveal>
        <footer className="mt-16 pt-8 border-t border-dev-border flex flex-wrap justify-between gap-4 text-xs text-dev-muted">
          <p>&copy; {new Date().getFullYear()} {personalData.name}</p>
        </footer>
      </div>
    </section>
  );
}
