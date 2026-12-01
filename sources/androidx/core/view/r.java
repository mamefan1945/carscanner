package androidx.core.view;

import android.os.CancellationSignal;
import android.view.View;
import android.view.Window;
import android.view.WindowInsetsController;
import android.view.WindowInsetsController$OnControllableInsetsChangedListener;
import android.view.animation.Interpolator;
import defpackage.bg0;
import defpackage.k11;
import defpackage.qv1;
import defpackage.uf2;
import defpackage.yf2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class r extends s {
    public final WindowInsetsControllerCompat a;
    public final WindowInsetsController b;
    public final k11 c;
    public final qv1 d;
    protected Window mWindow;

    public r(WindowInsetsController windowInsetsController, WindowInsetsControllerCompat windowInsetsControllerCompat, k11 k11Var) {
        this.d = new qv1(0);
        this.b = windowInsetsController;
        this.a = windowInsetsControllerCompat;
        this.c = k11Var;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v1, types: [java.lang.Object, xf2] */
    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // androidx.core.view.s
    public final void a(final WindowInsetsControllerCompat.OnControllableInsetsChangedListener onControllableInsetsChangedListener) {
        qv1 qv1Var = this.d;
        if (qv1Var.containsKey(onControllableInsetsChangedListener)) {
            return;
        }
        ?? r1 = new WindowInsetsController$OnControllableInsetsChangedListener() { // from class: xf2
            public final void onControllableInsetsChanged(WindowInsetsController windowInsetsController, int i) {
                onControllableInsetsChangedListener.onControllableInsetsChanged(this.a.a, i);
            }
        };
        qv1Var.put(onControllableInsetsChangedListener, r1);
        this.b.addOnControllableInsetsChangedListener(r1);
    }

    @Override // androidx.core.view.s
    public final void b(int i, long j, Interpolator interpolator, CancellationSignal cancellationSignal, WindowInsetsAnimationControlListenerCompat windowInsetsAnimationControlListenerCompat) {
        this.b.controlWindowInsetsAnimation(i, j, interpolator, cancellationSignal, new yf2(windowInsetsAnimationControlListenerCompat));
    }

    @Override // androidx.core.view.s
    public int c() {
        Window window = this.mWindow;
        if (window == null) {
            return this.b.getSystemBarsBehavior();
        }
        Object tag = window.getDecorView().getTag(356039078);
        if (tag != null) {
            return ((Integer) tag).intValue();
        }
        return 1;
    }

    @Override // androidx.core.view.s
    public final void d(int i) {
        if ((i & 8) != 0) {
            ((bg0) this.c.b).c();
        }
        this.b.hide(i & (-9));
    }

    @Override // androidx.core.view.s
    public boolean e() {
        return l(16, 16);
    }

    @Override // androidx.core.view.s
    public boolean f() {
        return l(8192, 8);
    }

    @Override // androidx.core.view.s
    public final void g(WindowInsetsControllerCompat.OnControllableInsetsChangedListener onControllableInsetsChangedListener) {
        WindowInsetsController$OnControllableInsetsChangedListener windowInsetsController$OnControllableInsetsChangedListenerD = uf2.d(this.d.remove(onControllableInsetsChangedListener));
        if (windowInsetsController$OnControllableInsetsChangedListenerD != null) {
            this.b.removeOnControllableInsetsChangedListener(windowInsetsController$OnControllableInsetsChangedListenerD);
        }
    }

    @Override // androidx.core.view.s
    public void h(boolean z) {
        Window window = this.mWindow;
        if (window != null) {
            if (!z) {
                m(16);
                return;
            } else {
                View decorView = window.getDecorView();
                decorView.setSystemUiVisibility(decorView.getSystemUiVisibility() | 16);
                return;
            }
        }
        WindowInsetsController windowInsetsController = this.b;
        if (z) {
            windowInsetsController.setSystemBarsAppearance(16, 16);
        } else {
            windowInsetsController.setSystemBarsAppearance(0, 16);
        }
    }

    @Override // androidx.core.view.s
    public void i(boolean z) {
        Window window = this.mWindow;
        if (window != null) {
            if (!z) {
                m(8192);
                return;
            } else {
                View decorView = window.getDecorView();
                decorView.setSystemUiVisibility(decorView.getSystemUiVisibility() | 8192);
                return;
            }
        }
        WindowInsetsController windowInsetsController = this.b;
        if (z) {
            windowInsetsController.setSystemBarsAppearance(8, 8);
        } else {
            windowInsetsController.setSystemBarsAppearance(0, 8);
        }
    }

    @Override // androidx.core.view.s
    public void j(int i) {
        Window window = this.mWindow;
        if (window == null) {
            this.b.setSystemBarsBehavior(i);
            return;
        }
        window.getDecorView().setTag(356039078, Integer.valueOf(i));
        if (i == 0) {
            m(6144);
            return;
        }
        if (i == 1) {
            m(4096);
            View decorView = this.mWindow.getDecorView();
            decorView.setSystemUiVisibility(decorView.getSystemUiVisibility() | 2048);
        } else {
            if (i != 2) {
                return;
            }
            m(2048);
            View decorView2 = this.mWindow.getDecorView();
            decorView2.setSystemUiVisibility(decorView2.getSystemUiVisibility() | 4096);
        }
    }

    @Override // androidx.core.view.s
    public final void k(int i) {
        if ((i & 8) != 0) {
            ((bg0) this.c.b).d();
        }
        this.b.show(i & (-9));
    }

    public final boolean l(int i, int i2) {
        Window window = this.mWindow;
        if (window != null) {
            return (window.getDecorView().getSystemUiVisibility() & i) != 0;
        }
        this.b.setSystemBarsAppearance(0, 0);
        return (this.b.getSystemBarsAppearance() & i2) != 0;
    }

    public final void m(int i) {
        View decorView = this.mWindow.getDecorView();
        decorView.setSystemUiVisibility((~i) & decorView.getSystemUiVisibility());
    }

    public r(Window window, WindowInsetsControllerCompat windowInsetsControllerCompat, k11 k11Var) {
        this(window.getInsetsController(), windowInsetsControllerCompat, k11Var);
        this.mWindow = window;
    }
}
