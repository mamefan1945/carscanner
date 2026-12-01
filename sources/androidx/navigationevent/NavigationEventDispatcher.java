package androidx.navigationevent;

import defpackage.b2;
import defpackage.cb;
import defpackage.hv1;
import defpackage.i21;
import defpackage.jj1;
import defpackage.my1;
import defpackage.p5;
import defpackage.q91;
import defpackage.w41;
import defpackage.wm3;
import defpackage.x41;
import defpackage.z41;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavigationEventDispatcher {
    public static final w41 Companion = new w41();
    public static final int PRIORITY_DEFAULT = 1;
    public static final int PRIORITY_OVERLAY = 0;
    public NavigationEventDispatcher a;
    public final OnBackCompletedFallback b;
    public final OnForwardCompletedFallback c;
    public boolean d;
    public boolean e;
    public final x41 f;
    public final i21 g;
    public final i21 h;
    public final i21 i;

    private NavigationEventDispatcher(NavigationEventDispatcher navigationEventDispatcher, OnBackCompletedFallback onBackCompletedFallback, OnForwardCompletedFallback onForwardCompletedFallback) {
        x41 x41Var;
        this.a = navigationEventDispatcher;
        this.b = onBackCompletedFallback;
        this.c = onForwardCompletedFallback;
        this.e = true;
        this.f = (navigationEventDispatcher == null || (x41Var = navigationEventDispatcher.f) == null) ? new x41() : x41Var;
        this.g = q91.a();
        this.h = q91.a();
        this.i = q91.a();
        NavigationEventDispatcher navigationEventDispatcher2 = this.a;
        if (navigationEventDispatcher2 != null) {
            navigationEventDispatcher2.g.f(this);
        }
    }

    public final void a() {
        if (f()) {
            my1.k("This NavigationEventDispatcher has already been disposed and cannot be used.");
        }
    }

    public final void addHandler(NavigationEventHandler<?> navigationEventHandler, int i) {
        navigationEventHandler.getClass();
        a();
        if (this.h.a(navigationEventHandler)) {
            x41 x41Var = this.f;
            x41Var.getClass();
            if (navigationEventHandler.g != null) {
                jj1.l(navigationEventHandler, "Handler '", "' is already registered with a dispatcher");
                return;
            }
            if (i == 0) {
                x41Var.e.addFirst(navigationEventHandler);
            } else {
                if (i != 1) {
                    jj1.h(b2.j(i, "Unsupported priority value: "));
                    return;
                }
                x41Var.f.addFirst(navigationEventHandler);
            }
            navigationEventHandler.g = this;
            x41Var.b();
        }
    }

    public final void addInput(NavigationEventInput navigationEventInput, int i) {
        navigationEventInput.getClass();
        a();
        if (i != 1 && i != 0) {
            p5.i(b2.j(i, "Unsupported priority value: "));
        } else if (this.i.a(navigationEventInput)) {
            this.f.a(this, navigationEventInput, i);
        }
    }

    public final void b(NavigationEventInput navigationEventInput, int i) {
        a();
        if (isEnabled()) {
            x41 x41Var = this.f;
            x41Var.getClass();
            if (navigationEventInput.equals(x41Var.i) && i == x41Var.h) {
                NavigationEventHandler navigationEventHandlerC = x41Var.g;
                if (navigationEventHandlerC == null) {
                    navigationEventHandlerC = x41Var.c(i);
                }
                x41Var.g = null;
                x41Var.h = 0;
                x41Var.i = null;
                if (i != -1) {
                    if (i == 1 && navigationEventHandlerC != null) {
                        navigationEventHandlerC.d = a.INSTANCE;
                        navigationEventHandlerC.onForwardCancelled();
                    }
                } else if (navigationEventHandlerC != null) {
                    navigationEventHandlerC.d = a.INSTANCE;
                    navigationEventHandlerC.onBackCancelled();
                }
                x41Var.a.setValue(a.INSTANCE);
            }
        }
    }

    public final void c(NavigationEventInput navigationEventInput, int i) {
        a();
        if (isEnabled()) {
            x41 x41Var = this.f;
            x41Var.getClass();
            if (navigationEventInput.equals(x41Var.i) && i == x41Var.h) {
                NavigationEventHandler navigationEventHandlerC = x41Var.g;
                if (navigationEventHandlerC == null) {
                    navigationEventHandlerC = x41Var.c(i);
                }
                x41Var.g = null;
                x41Var.h = 0;
                x41Var.i = null;
                if (i != -1) {
                    if (i == 1) {
                        if (navigationEventHandlerC == null) {
                            OnForwardCompletedFallback onForwardCompletedFallback = this.c;
                            if (onForwardCompletedFallback != null) {
                                onForwardCompletedFallback.onForwardCompletedFallback();
                            }
                        } else {
                            navigationEventHandlerC.d = a.INSTANCE;
                            navigationEventHandlerC.onForwardCompleted();
                        }
                    }
                } else if (navigationEventHandlerC == null) {
                    OnBackCompletedFallback onBackCompletedFallback = this.b;
                    if (onBackCompletedFallback != null) {
                        onBackCompletedFallback.onBackCompletedFallback();
                    }
                } else {
                    navigationEventHandlerC.d = a.INSTANCE;
                    navigationEventHandlerC.onBackCompleted();
                }
                x41Var.a.setValue(a.INSTANCE);
            }
        }
    }

    public final void d(NavigationEventInput navigationEventInput, int i, NavigationEvent navigationEvent) {
        a();
        if (isEnabled()) {
            x41 x41Var = this.f;
            x41Var.getClass();
            if (navigationEventInput.equals(x41Var.i) && i == x41Var.h) {
                NavigationEventHandler navigationEventHandlerC = x41Var.g;
                if (navigationEventHandlerC == null) {
                    navigationEventHandlerC = x41Var.c(i);
                }
                if (i != -1) {
                    if (i == 1 && navigationEventHandlerC != null) {
                        navigationEventHandlerC.d = new z41(navigationEvent, 1);
                        navigationEventHandlerC.onForwardProgressed(navigationEvent);
                    }
                } else if (navigationEventHandlerC != null) {
                    navigationEventHandlerC.d = new z41(navigationEvent, -1);
                    navigationEventHandlerC.onBackProgressed(navigationEvent);
                }
                x41Var.a.f(null, new z41(navigationEvent, i));
            }
        }
    }

    public final void dispose() {
        i21 i21Var;
        a();
        boolean z = true;
        this.d = true;
        cb cbVar = new cb();
        cbVar.addLast(this);
        while (!cbVar.isEmpty()) {
            NavigationEventDispatcher navigationEventDispatcher = (NavigationEventDispatcher) cbVar.removeFirst();
            navigationEventDispatcher.d = z;
            i21 i21Var2 = navigationEventDispatcher.h;
            i21 i21Var3 = navigationEventDispatcher.i;
            i21 i21Var4 = navigationEventDispatcher.g;
            Object[] objArr = i21Var4.elements;
            long[] jArr = i21Var4.nodes;
            int i = i21Var4.tail;
            while (i != Integer.MAX_VALUE) {
                int i2 = (int) (hv1.NodeLinkMask & (jArr[i] >> 31));
                cbVar.addLast((NavigationEventDispatcher) objArr[i]);
                i = i2;
            }
            i21 i21VarK = wm3.k(i21Var3);
            Object[] objArr2 = i21VarK.elements;
            long[] jArr2 = i21VarK.nodes;
            int i3 = i21VarK.tail;
            while (i3 != Integer.MAX_VALUE) {
                cb cbVar2 = cbVar;
                int i4 = (int) ((jArr2[i3] >> 31) & hv1.NodeLinkMask);
                NavigationEventInput navigationEventInput = (NavigationEventInput) objArr2[i3];
                x41 x41Var = this.f;
                x41Var.getClass();
                navigationEventInput.getClass();
                x41Var.l.g(navigationEventInput);
                x41Var.k.g(navigationEventInput);
                x41Var.j.g(navigationEventInput);
                navigationEventInput.a = null;
                navigationEventInput.onRemoved();
                i3 = i4;
                cbVar = cbVar2;
            }
            cb cbVar3 = cbVar;
            i21Var3.b();
            i21 i21VarK2 = wm3.k(i21Var2);
            Object[] objArr3 = i21VarK2.elements;
            long[] jArr3 = i21VarK2.nodes;
            int i5 = i21VarK2.tail;
            while (i5 != Integer.MAX_VALUE) {
                int i6 = (int) ((jArr3[i5] >> 31) & hv1.NodeLinkMask);
                ((NavigationEventHandler) objArr3[i5]).remove();
                i5 = i6;
            }
            i21Var2.b();
            i21Var4.b();
            NavigationEventDispatcher navigationEventDispatcher2 = navigationEventDispatcher.a;
            if (navigationEventDispatcher2 != null && (i21Var = navigationEventDispatcher2.g) != null) {
                i21Var.g(navigationEventDispatcher);
            }
            navigationEventDispatcher.a = null;
            cbVar = cbVar3;
            z = true;
        }
    }

    public final void e(NavigationEventInput navigationEventInput, int i, NavigationEvent navigationEvent) {
        a();
        if (isEnabled()) {
            x41 x41Var = this.f;
            x41Var.getClass();
            if (x41Var.h != 0) {
                return;
            }
            NavigationEventHandler navigationEventHandlerC = x41Var.c(i);
            x41Var.g = navigationEventHandlerC;
            x41Var.h = i;
            x41Var.i = navigationEventInput;
            if (navigationEvent != null) {
                if (i != -1) {
                    if (i == 1 && navigationEventHandlerC != null) {
                        navigationEventHandlerC.d = new z41(navigationEvent, 1);
                        navigationEventHandlerC.onForwardStarted(navigationEvent);
                    }
                } else if (navigationEventHandlerC != null) {
                    navigationEventHandlerC.d = new z41(navigationEvent, -1);
                    navigationEventHandlerC.onBackStarted(navigationEvent);
                }
                x41Var.a.f(null, new z41(navigationEvent, i));
            }
        }
    }

    public final boolean f() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null || !navigationEventDispatcher.f()) {
            return this.d;
        }
        return true;
    }

    public final StateFlow<NavigationEventHistory> getHistory() {
        return this.f.d;
    }

    public final StateFlow<NavigationEventTransitionState> getTransitionState() {
        return this.f.b;
    }

    public final boolean isEnabled() {
        NavigationEventDispatcher navigationEventDispatcher = this.a;
        if (navigationEventDispatcher == null || navigationEventDispatcher.isEnabled()) {
            return this.e;
        }
        return false;
    }

    public final void removeInput(NavigationEventInput navigationEventInput) {
        navigationEventInput.getClass();
        a();
        if (this.i.g(navigationEventInput)) {
            x41 x41Var = this.f;
            x41Var.getClass();
            x41Var.l.g(navigationEventInput);
            x41Var.k.g(navigationEventInput);
            x41Var.j.g(navigationEventInput);
            navigationEventInput.a = null;
            navigationEventInput.onRemoved();
        }
    }

    public final void setEnabled(boolean z) {
        a();
        if (this.e == z) {
            return;
        }
        this.e = z;
        this.f.b();
    }

    public final void addInput(NavigationEventInput navigationEventInput) {
        navigationEventInput.getClass();
        a();
        if (this.i.a(navigationEventInput)) {
            this.f.a(this, navigationEventInput, -1);
        }
    }

    public NavigationEventDispatcher() {
        this(null, null, null);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventDispatcher(OnBackCompletedFallback onBackCompletedFallback) {
        this(null, onBackCompletedFallback, null);
        onBackCompletedFallback.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventDispatcher(OnBackCompletedFallback onBackCompletedFallback, OnForwardCompletedFallback onForwardCompletedFallback) {
        this(null, onBackCompletedFallback, onForwardCompletedFallback);
        onBackCompletedFallback.getClass();
        onForwardCompletedFallback.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavigationEventDispatcher(NavigationEventDispatcher navigationEventDispatcher) {
        this(navigationEventDispatcher, null, null);
        navigationEventDispatcher.getClass();
    }

    public final void addHandler(NavigationEventHandler<?> navigationEventHandler) {
        navigationEventHandler.getClass();
        addHandler(navigationEventHandler, 1);
    }
}
