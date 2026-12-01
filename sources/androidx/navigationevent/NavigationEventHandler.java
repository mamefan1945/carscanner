package androidx.navigationevent;

import androidx.navigationevent.NavigationEventInfo;
import defpackage.x41;
import defpackage.y40;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class NavigationEventHandler<T extends NavigationEventInfo> {
    public NavigationEventInfo a;
    public List b;
    public List c;
    public NavigationEventTransitionState d;
    public boolean e;
    public boolean f;
    public NavigationEventDispatcher g;

    public NavigationEventHandler(T t, boolean z, boolean z2) {
        t.getClass();
        this.a = t;
        y40 y40Var = y40.INSTANCE;
        this.b = y40Var;
        this.c = y40Var;
        this.d = a.INSTANCE;
        this.e = z;
        this.f = z2;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static void a(NavigationEventHandler navigationEventHandler, NavigationEventInfo navigationEventInfo, List list, int i) {
        if ((i & 2) != 0) {
            list = y40.INSTANCE;
        }
        navigationEventHandler.setInfo(navigationEventInfo, list, y40.INSTANCE);
    }

    public final List<T> getBackInfo() {
        return this.b;
    }

    public final T getCurrentInfo() {
        return (T) this.a;
    }

    public final List<T> getForwardInfo() {
        return this.c;
    }

    public final NavigationEventTransitionState getTransitionState() {
        return this.d;
    }

    public final boolean isBackEnabled() {
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || navigationEventDispatcher.isEnabled()) {
            return this.e;
        }
        return false;
    }

    public final boolean isForwardEnabled() {
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || navigationEventDispatcher.isEnabled()) {
            return this.f;
        }
        return false;
    }

    public void onBackCompleted() {
        throw new UnsupportedOperationException("A handler that receives a 'backCompleted' event must override 'onBackCompleted()' to handle the callback.");
    }

    public void onBackProgressed(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
    }

    public void onBackStarted(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
    }

    public void onForwardCompleted() {
        throw new UnsupportedOperationException("A handler that receives a 'forwardCompleted' event must override 'onForwardCompleted()' to handle the callback.");
    }

    public void onForwardProgressed(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
    }

    public void onForwardStarted(NavigationEvent navigationEvent) {
        navigationEvent.getClass();
    }

    public final void remove() {
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || !navigationEventDispatcher.h.g(this)) {
            return;
        }
        x41 x41Var = navigationEventDispatcher.f;
        x41Var.getClass();
        if (equals(x41Var.g)) {
            int i = x41Var.h;
            if (i == -1) {
                this.d = a.INSTANCE;
                onBackCancelled();
            } else if (i == 1) {
                this.d = a.INSTANCE;
                onForwardCancelled();
            }
            x41Var.g = null;
            x41Var.h = 0;
            x41Var.i = null;
        }
        x41Var.e.remove(this);
        x41Var.f.remove(this);
        this.g = null;
        x41Var.b();
    }

    public final void setBackEnabled(boolean z) {
        x41 x41Var;
        if (this.e == z) {
            return;
        }
        this.e = z;
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || (x41Var = navigationEventDispatcher.f) == null) {
            return;
        }
        x41Var.b();
    }

    public final void setForwardEnabled(boolean z) {
        x41 x41Var;
        if (this.f == z) {
            return;
        }
        this.f = z;
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || (x41Var = navigationEventDispatcher.f) == null) {
            return;
        }
        x41Var.b();
    }

    public final void setInfo(T t, List<? extends T> list, List<? extends T> list2) {
        x41 x41Var;
        t.getClass();
        list.getClass();
        list2.getClass();
        this.a = t;
        this.b = list;
        this.c = list2;
        NavigationEventDispatcher navigationEventDispatcher = this.g;
        if (navigationEventDispatcher == null || (x41Var = navigationEventDispatcher.f) == null) {
            return;
        }
        x41Var.d(this);
    }

    public void onBackCancelled() {
    }

    public void onForwardCancelled() {
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventHandler(T t, boolean z) {
        this(t, z, false);
        t.getClass();
    }

    public final void setInfo(T t, List<? extends T> list) {
        t.getClass();
        list.getClass();
        a(this, t, list, 4);
    }

    public final void setInfo(T t) {
        t.getClass();
        a(this, t, null, 6);
    }
}
