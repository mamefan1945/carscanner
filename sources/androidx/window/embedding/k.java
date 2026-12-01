package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.os.IBinder;
import android.util.Log;
import androidx.window.WindowSdkExtensions;
import androidx.window.embedding.SplitAttributes;
import androidx.window.embedding.d;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;
import androidx.window.extensions.embedding.SplitAttributesCalculatorParams;
import androidx.window.reflection.JFunction2;
import defpackage.a40;
import defpackage.ao;
import defpackage.b40;
import defpackage.dm0;
import defpackage.fs;
import defpackage.hs;
import defpackage.im0;
import defpackage.jj1;
import defpackage.ln;
import defpackage.nh;
import defpackage.pa2;
import defpackage.pj1;
import defpackage.r3;
import defpackage.u3;
import defpackage.w30;
import defpackage.wa;
import defpackage.x30;
import defpackage.z30;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.lang.reflect.Proxy;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Set;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k implements b40 {
    public static final z30 Companion = new z30();
    public static final boolean DEBUG = true;
    public final ActivityEmbeddingComponent a;
    public final d b;
    public final hs c;
    public final Context d;
    public final o e;
    public final u3 f;
    public final WindowSdkExtensions g = WindowSdkExtensions.Companion.getInstance();
    public boolean h;

    public k(ActivityEmbeddingComponent activityEmbeddingComponent, d dVar, hs hsVar, Context context, o oVar, u3 u3Var) {
        this.a = activityEmbeddingComponent;
        this.b = dVar;
        this.c = hsVar;
        this.d = context;
        this.e = oVar;
        this.f = u3Var;
    }

    public static void c(ActivityEmbeddingComponent activityEmbeddingComponent) {
        activityEmbeddingComponent.invalidateTopVisibleSplitAttributes();
    }

    public final void a() {
        this.g.a(2);
        this.a.clearSplitAttributesCalculator();
        this.h = false;
        g();
    }

    public final void b(Set set) {
        this.g.a(5);
        ActivityEmbeddingComponent activityEmbeddingComponent = this.a;
        LinkedHashSet linkedHashSet = new LinkedHashSet();
        Iterator it = set.iterator();
        while (it.hasNext()) {
            ActivityStack activityStack = (ActivityStack) it.next();
            activityStack.getClass();
            WindowSdkExtensions.Companion.getInstance().a(5);
            androidx.window.extensions.embedding.ActivityStack.Token token = activityStack.c;
            token.getClass();
            linkedHashSet.add(token);
        }
        activityEmbeddingComponent.finishActivityStacksWithTokens(linkedHashSet);
    }

    public final boolean d(Activity activity) {
        return this.a.isActivityEmbedded(activity);
    }

    public final boolean e(int i, SplitPinRule splitPinRule) {
        this.g.a(5);
        return this.a.pinTopActivityStack(i, this.b.q(this.d, splitPinRule));
    }

    public final void f(ao aoVar) {
        this.a.setSplitInfoCallback(new x30(aoVar, this, (byte) 0));
    }

    public final void g() {
        if (this.g.getExtensionVersion() < 5 || this.h || this.b.e == null) {
            return;
        }
        this.a.setSplitAttributesCalculator(new w30());
    }

    public final void h(ao aoVar) throws IllegalAccessException, NoSuchMethodException, InvocationTargetException {
        int extensionVersion = this.g.getExtensionVersion();
        if (extensionVersion != 1) {
            if (2 <= extensionVersion && extensionVersion < 5) {
                f(aoVar);
                return;
            } else {
                if (5 > extensionVersion || extensionVersion > Integer.MAX_VALUE) {
                    return;
                }
                f(aoVar);
                this.a.registerActivityStackCallback(new wa((byte) 2), new r3(aoVar, this.b));
                return;
            }
        }
        ActivityEmbeddingComponent activityEmbeddingComponent = this.a;
        ln lnVarA = pj1.a(List.class);
        a40 a40Var = new a40(aoVar, this);
        Class<?> cls = activityEmbeddingComponent.getClass();
        hs hsVar = this.c;
        Method method = cls.getMethod("setSplitInfoCallback", hsVar.d());
        Object objNewProxyInstance = Proxy.newProxyInstance(hsVar.a, new Class[]{hsVar.d()}, new fs(lnVarA, a40Var));
        objNewProxyInstance.getClass();
        method.invoke(activityEmbeddingComponent, objNewProxyInstance);
    }

    public final void i(EmbeddingConfiguration embeddingConfiguration) {
        this.g.a(5);
        this.b.e = embeddingConfiguration;
        g();
        this.a.invalidateTopVisibleSplitAttributes();
    }

    public final void j(Set set) {
        Context context;
        set.getClass();
        Iterator it = set.iterator();
        do {
            boolean zHasNext = it.hasNext();
            context = this.d;
            if (zHasNext) {
            }
            this.a.setEmbeddingRules(this.b.e(context, set));
        } while (!(((EmbeddingRule) it.next()) instanceof SplitRule));
        if (!im0.c(SplitController.Companion.getInstance(context).getSplitSupportStatus(), SplitController.SplitSupportStatus.SPLIT_AVAILABLE)) {
            nh.INSTANCE.getClass();
            if (nh.a == pa2.LOG) {
                Log.w("EmbeddingCompat", "Cannot set SplitRule because ActivityEmbedding Split is not supported or PROPERTY_ACTIVITY_EMBEDDING_SPLITS_ENABLED is not set.");
                return;
            }
            return;
        }
        this.a.setEmbeddingRules(this.b.e(context, set));
    }

    public final void k(final Function1 function1) {
        this.g.a(2);
        ActivityEmbeddingComponent activityEmbeddingComponent = this.a;
        final d dVar = this.b;
        activityEmbeddingComponent.setSplitAttributesCalculator(new JFunction2() { // from class: l30
            @Override // androidx.window.reflection.JFunction2
            public final Object apply(Object obj) {
                d dVar2 = dVar;
                Function1 function2 = function1;
                SplitAttributesCalculatorParams splitAttributesCalculatorParams = (SplitAttributesCalculatorParams) obj;
                splitAttributesCalculatorParams.getClass();
                return dVar2.o((SplitAttributes) function2.invoke(d.b(splitAttributesCalculatorParams)));
            }
        });
        this.h = true;
    }

    public final void l(int i) {
        this.g.a(5);
        this.a.unpinTopActivityStack(i);
    }

    public final void m(SplitInfo splitInfo, SplitAttributes splitAttributes) {
        WindowSdkExtensions windowSdkExtensions = this.g;
        windowSdkExtensions.a(3);
        int extensionVersion = windowSdkExtensions.getExtensionVersion();
        ActivityEmbeddingComponent activityEmbeddingComponent = this.a;
        d dVar = this.b;
        if (extensionVersion >= 5) {
            WindowSdkExtensions.Companion.getInstance().a(5);
            androidx.window.extensions.embedding.SplitInfo.Token token = splitInfo.e;
            if (token != null) {
                activityEmbeddingComponent.updateSplitAttributes(token, dVar.o(splitAttributes));
                return;
            } else {
                jj1.h("Required value was null.");
                return;
            }
        }
        WindowSdkExtensions.Companion.getInstance().b(new dm0(3, 4, 1));
        IBinder iBinder = splitInfo.d;
        if (iBinder != null) {
            activityEmbeddingComponent.updateSplitAttributes(iBinder, dVar.o(splitAttributes));
        } else {
            jj1.h("Required value was null.");
        }
    }
}
