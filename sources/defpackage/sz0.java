package defpackage;

import androidx.core.view.MenuProvider;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;
import java.util.HashMap;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sz0 {
    public final Runnable a;
    public final CopyOnWriteArrayList b = new CopyOnWriteArrayList();
    public final HashMap c = new HashMap();

    public sz0(Runnable runnable) {
        this.a = runnable;
    }

    public final void a(MenuProvider menuProvider, LifecycleOwner lifecycleOwner) {
        this.b.add(menuProvider);
        this.a.run();
        Lifecycle lifecycle = lifecycleOwner.getLifecycle();
        HashMap map = this.c;
        rz0 rz0Var = (rz0) map.remove(menuProvider);
        if (rz0Var != null) {
            rz0Var.a.removeObserver(rz0Var.b);
            rz0Var.b = null;
        }
        map.put(menuProvider, new rz0(lifecycle, new zp(this, menuProvider, (byte) 2)));
    }

    public final void b(final MenuProvider menuProvider, LifecycleOwner lifecycleOwner, final Lifecycle.State state) {
        Lifecycle lifecycle = lifecycleOwner.getLifecycle();
        HashMap map = this.c;
        rz0 rz0Var = (rz0) map.remove(menuProvider);
        if (rz0Var != null) {
            rz0Var.a.removeObserver(rz0Var.b);
            rz0Var.b = null;
        }
        map.put(menuProvider, new rz0(lifecycle, new n() { // from class: qz0
            @Override // androidx.lifecycle.n
            public final void i(LifecycleOwner lifecycleOwner2, Lifecycle.Event event) {
                sz0 sz0Var = this.a;
                Runnable runnable = sz0Var.a;
                CopyOnWriteArrayList copyOnWriteArrayList = sz0Var.b;
                Lifecycle.State state2 = state;
                Lifecycle.Event eventUpTo = Lifecycle.Event.upTo(state2);
                MenuProvider menuProvider2 = menuProvider;
                if (event == eventUpTo) {
                    copyOnWriteArrayList.add(menuProvider2);
                    runnable.run();
                } else if (event == Lifecycle.Event.ON_DESTROY) {
                    sz0Var.c(menuProvider2);
                } else if (event == Lifecycle.Event.downFrom(state2)) {
                    copyOnWriteArrayList.remove(menuProvider2);
                    runnable.run();
                }
            }
        }));
    }

    public final void c(MenuProvider menuProvider) {
        this.b.remove(menuProvider);
        rz0 rz0Var = (rz0) this.c.remove(menuProvider);
        if (rz0Var != null) {
            rz0Var.a.removeObserver(rz0Var.b);
            rz0Var.b = null;
        }
        this.a.run();
    }
}
