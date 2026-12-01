package androidx.navigationevent;

import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class NavigationEventInput {
    public NavigationEventDispatcher a;
    public boolean b;
    public boolean c;

    public final void dispatchOnBackCancelled() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
            return;
        }
        if (!this.b) {
            navigationEventDispatcher.e(this, -1, null);
        }
        navigationEventDispatcher.b(this, -1);
        this.b = false;
    }

    public final void dispatchOnBackCompleted() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
            return;
        }
        if (!this.b) {
            navigationEventDispatcher.e(this, -1, null);
        }
        navigationEventDispatcher.c(this, -1);
        this.b = false;
    }

    public final void dispatchOnBackProgressed(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
        } else if (this.b) {
            navigationEventDispatcher.d(this, -1, navigationEvent);
        }
    }

    public final void dispatchOnBackStarted(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
        } else {
            if (this.b) {
                return;
            }
            navigationEventDispatcher.e(this, -1, navigationEvent);
            this.b = true;
        }
    }

    public final void dispatchOnForwardCancelled() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
            return;
        }
        if (!this.c) {
            navigationEventDispatcher.e(this, 1, null);
        }
        navigationEventDispatcher.b(this, 1);
        this.c = false;
    }

    public final void dispatchOnForwardCompleted() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
            return;
        }
        if (!this.c) {
            navigationEventDispatcher.e(this, 1, null);
        }
        navigationEventDispatcher.c(this, 1);
        this.c = false;
    }

    public final void dispatchOnForwardProgressed(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
        } else if (this.c) {
            navigationEventDispatcher.d(this, 1, navigationEvent);
        }
    }

    public final void dispatchOnForwardStarted(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null) {
            my1.k("This input is not added to any dispatcher.");
        } else {
            if (this.c) {
                return;
            }
            navigationEventDispatcher.e(this, 1, navigationEvent);
            this.c = true;
        }
    }

    public void onAdded(NavigationEventDispatcher navigationEventDispatcher) {
        navigationEventDispatcher.getClass();
    }

    public void onHistoryChanged(NavigationEventHistory navigationEventHistory) {
        navigationEventHistory.getClass();
    }

    public void onRemoved() {
    }

    public void onHasEnabledHandlersChanged(boolean z) {
    }
}
