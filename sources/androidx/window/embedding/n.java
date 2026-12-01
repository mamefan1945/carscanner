package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import android.util.Log;
import androidx.window.WindowSdkExtensions;
import defpackage.ao;
import defpackage.b40;
import defpackage.g9;
import defpackage.j02;
import defpackage.jb;
import defpackage.r2;
import defpackage.u3;
import defpackage.uo;
import defpackage.w82;
import defpackage.wa;
import defpackage.x70;
import defpackage.y40;
import defpackage.y70;
import java.lang.reflect.InvocationTargetException;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Set;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n implements EmbeddingBackend {
    public static volatile n g;
    public final Context a;
    public final b40 b;
    public final CopyOnWriteArrayList c;
    public final ao d;
    public final g9 e;
    public final j02 f;
    public static final x70 Companion = new x70();
    public static final ReentrantLock h = new ReentrantLock();

    public n(Context context, k kVar) throws IllegalAccessException, NoSuchMethodException, InvocationTargetException {
        this.a = context;
        this.b = kVar;
        ao aoVar = new ao(this);
        this.d = aoVar;
        this.c = new CopyOnWriteArrayList();
        if (kVar != null) {
            kVar.h(aoVar);
        }
        this.e = new g9((byte) 8);
        this.f = new j02(new m(this));
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void a(String str, wa waVar, r2 r2Var) {
        w82 w82Var;
        b40 b40Var = this.b;
        if (b40Var != null) {
            o oVar = ((k) b40Var).e;
            if (oVar != null) {
                oVar.a(str, waVar, r2Var);
            } else {
                Log.w("EmbeddingCompat", "overlayInfo is not supported on device less than version 5");
                r2Var.accept(new OverlayInfo(str, null, null));
            }
            w82Var = w82.INSTANCE;
        } else {
            w82Var = null;
        }
        if (w82Var == null) {
            r2Var.accept(new OverlayInfo(str, null, null));
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void b(String str, OverlayAttributes overlayAttributes) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            k kVar = (k) b40Var;
            kVar.g.a(8);
            o oVar = kVar.e;
            oVar.getClass();
            oVar.h(str, overlayAttributes);
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void c(r2 r2Var) {
        o oVar;
        b40 b40Var = this.b;
        if (b40Var == null || (oVar = ((k) b40Var).e) == null) {
            return;
        }
        oVar.e(r2Var);
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void d(Function1 function1) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            k kVar = (k) b40Var;
            kVar.g.a(8);
            o oVar = kVar.e;
            oVar.getClass();
            ReentrantLock reentrantLock = oVar.c;
            reentrantLock.lock();
            try {
                oVar.d = function1;
            } finally {
                reentrantLock.unlock();
            }
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void e(Set set) {
        set.getClass();
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            g9 g9Var = this.e;
            g9Var.getClass();
            ((jb) g9Var.b).clear();
            ((HashMap) g9Var.c).clear();
            Iterator it = set.iterator();
            while (it.hasNext()) {
                g9Var.p((EmbeddingRule) it.next(), true);
            }
            b40 b40Var = this.b;
            if (b40Var != null) {
                ((k) b40Var).j(l());
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void f(Activity activity, wa waVar, r2 r2Var) {
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            if (this.b == null) {
                Log.v("EmbeddingBackend", "Extension not loaded, skipping callback registration.");
                r2Var.accept(y40.INSTANCE);
            } else {
                y70 y70Var = new y70(activity, waVar, r2Var);
                this.c.add(y70Var);
                y70Var.a((List) this.d.b);
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void g(r2 r2Var) {
        CopyOnWriteArrayList<y70> copyOnWriteArrayList = this.c;
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            for (y70 y70Var : copyOnWriteArrayList) {
                if (y70Var.b == r2Var) {
                    copyOnWriteArrayList.remove(y70Var);
                    break;
                }
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final boolean h(Activity activity) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            return ((k) b40Var).d(activity);
        }
        return false;
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final Bundle i(Bundle bundle, OverlayCreateParams overlayCreateParams) {
        if (this.b != null) {
            a.INSTANCE.getClass();
            WindowSdkExtensions.Companion.getInstance().a(8);
            bundle.putString("androidx.window.extensions.embedding.OverlayTag", overlayCreateParams.getTag());
            EmbeddingBounds bounds = overlayCreateParams.getOverlayAttributes().getBounds();
            Bundle bundle2 = new Bundle();
            bundle2.putInt("androidx.window.embedding.EmbeddingBounds.alignment", bounds.getAlignment().a);
            a.a(bundle2, "androidx.window.embedding.EmbeddingBounds.width", bounds.getWidth());
            a.a(bundle2, "androidx.window.embedding.EmbeddingBounds.height", bounds.getHeight());
            bundle.putBundle("androidx.window.embedding.EmbeddingBounds", bundle2);
        }
        return bundle;
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void j(EmbeddingRule embeddingRule) {
        g9 g9Var = this.e;
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            g9Var.getClass();
            jb jbVar = (jb) g9Var.b;
            if (jbVar.contains(embeddingRule)) {
                if (jbVar.contains(embeddingRule)) {
                    jbVar.remove(embeddingRule);
                    if (embeddingRule.getTag() != null) {
                        ((HashMap) g9Var.c).remove(embeddingRule.getTag());
                    }
                }
                b40 b40Var = this.b;
                if (b40Var != null) {
                    ((k) b40Var).j(l());
                }
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void k(int i) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            ((k) b40Var).l(i);
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final Set l() {
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            return uo.a0((jb) this.e.b);
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void m(Set set) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            ((k) b40Var).b(set);
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void n(SplitInfo splitInfo, SplitAttributes splitAttributes) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            ((k) b40Var).m(splitInfo, splitAttributes);
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void o() {
        b40 b40Var = this.b;
        if (b40Var != null) {
            k kVar = (k) b40Var;
            kVar.g.a(8);
            o oVar = kVar.e;
            oVar.getClass();
            ReentrantLock reentrantLock = oVar.c;
            reentrantLock.lock();
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void p() {
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            b40 b40Var = this.b;
            if (b40Var != null) {
                ((k) b40Var).a();
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void q(Activity activity, r2 r2Var) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            u3 u3Var = ((k) b40Var).f;
            if (u3Var != null) {
                u3Var.a(activity, r2Var);
            } else {
                Log.w("EmbeddingCompat", "EmbeddedActivityWindowInfo is not supported on device less than version 6");
            }
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final Bundle r(Bundle bundle, ActivityStack activityStack) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            ((k) b40Var).g.a(5);
            a aVar = a.INSTANCE;
            WindowSdkExtensions.Companion.getInstance().a(5);
            androidx.window.extensions.embedding.ActivityStack.Token token = activityStack.c;
            token.getClass();
            aVar.getClass();
            a.b(bundle, token);
        }
        return bundle;
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void s(EmbeddingRule embeddingRule) {
        g9 g9Var = this.e;
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            g9Var.getClass();
            if (!((jb) g9Var.b).contains(embeddingRule)) {
                g9Var.p(embeddingRule, false);
                b40 b40Var = this.b;
                if (b40Var != null) {
                    ((k) b40Var).j(l());
                }
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final boolean t(int i, SplitPinRule splitPinRule) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            return ((k) b40Var).e(i, splitPinRule);
        }
        return false;
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void u(Function1 function1) {
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            b40 b40Var = this.b;
            if (b40Var != null) {
                ((k) b40Var).k(function1);
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final SplitController.SplitSupportStatus v() {
        return (SplitController.SplitSupportStatus) this.f.getValue();
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void w(EmbeddingConfiguration embeddingConfiguration) {
        b40 b40Var = this.b;
        if (b40Var != null) {
            ((k) b40Var).i(embeddingConfiguration);
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final ActivityStack x(Activity activity) {
        ActivityStack primaryActivityStack;
        Object next;
        ao aoVar = this.d;
        ReentrantLock reentrantLock = h;
        reentrantLock.lock();
        try {
            Iterator it = ((List) aoVar.c).iterator();
            do {
                primaryActivityStack = null;
                if (!it.hasNext()) {
                    next = null;
                    break;
                }
                next = it.next();
            } while (!((ActivityStack) next).contains(activity));
            ActivityStack activityStack = (ActivityStack) next;
            if (activityStack == null) {
                for (SplitInfo splitInfo : (List) aoVar.b) {
                    if (splitInfo.contains(activity)) {
                        if (splitInfo.getPrimaryActivityStack().contains(activity)) {
                            primaryActivityStack = splitInfo.getPrimaryActivityStack();
                            break;
                        }
                        if (splitInfo.getSecondaryActivityStack().contains(activity)) {
                            primaryActivityStack = splitInfo.getSecondaryActivityStack();
                            break;
                        }
                    }
                }
                activityStack = primaryActivityStack;
            }
            reentrantLock.unlock();
            return activityStack;
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void y(r2 r2Var) {
        u3 u3Var;
        b40 b40Var = this.b;
        if (b40Var == null || (u3Var = ((k) b40Var).f) == null) {
            return;
        }
        u3Var.b(r2Var);
    }

    @Override // androidx.window.embedding.EmbeddingBackend
    public final void z() {
        b40 b40Var = this.b;
        if (b40Var != null) {
            k kVar = (k) b40Var;
            kVar.g.a(3);
            k.c(kVar.a);
        }
    }
}
