import { Component, inject, signal } from '@angular/core';
import { TextService } from './services/text';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  private textService = inject(TextService);
  
  generatedPassword = signal('');
  loadedText = signal('');
  errorMessage = signal('');
  Theme = signal<"dark" | "light">("dark");

  onSave(content: string)
  {
    this.errorMessage.set('');

    if (!content.trim()) {
      this.errorMessage.set("Note can't be empty.");
      return;
    }

    this.textService.createText(content).subscribe({
      next: (res) => {
        this.generatedPassword.set(res.textPassword);
      },
      error: (err) => {
        if (err.status === 404) {
        this.errorMessage.set("Couldn't save the note for this password.");
        }
        else if (err.status === 429) {
        this.errorMessage.set("Too many requests! Please wait a minute.");
        }
        else if(err.status === 400)
        {
          this.errorMessage.set("Max length is 5000 characters.");
        }
        else {
        this.errorMessage.set("Failed to save the message.");
        }
      } 
    });
  }

   onLoad(password: string, textareaEl: HTMLTextAreaElement)
  {
    this.errorMessage.set('');
    this.textService.getTextByPassword(password).subscribe({
      next: (res) => {
        this.loadedText.set(res.textContent);
        textareaEl.value = res.textContent;
      },
      error: (err) => {
        if (err.status === 404) {
          this.errorMessage.set("Couldn't find any note for this password.");
        }
        else if (err.status === 429) {
          this.errorMessage.set("Too many requests! Please wait a minute.");
        }
        else {
          this.errorMessage.set("Failed to load the message.");
        }
      }
    });
  }
  copyPassword(password: string)
  {
    if(!password)
    {
      this.errorMessage.set("Password can't be empty")
      return;
    }
    navigator.clipboard.writeText(password);
  }

  changeTheme()
  {
    this.Theme.update(c => (c === "dark") ? "light" : "dark");
  }
}
