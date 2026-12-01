package defpackage;

import android.app.Activity;
import android.content.Context;
import android.os.IBinder;
import androidx.window.layout.WindowLayoutInfo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.concurrent.CopyOnWriteArrayList;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gv1 implements we2 {
    public static final boolean DEBUG = false;
    public static volatile gv1 c;
    public final z70 a;
    public final CopyOnWriteArrayList b = new CopyOnWriteArrayList();
    public static final ev1 Companion = new ev1();
    public static final ReentrantLock d = new ReentrantLock();

    public gv1(dv1 dv1Var) {
        this.a = dv1Var;
        if (dv1Var != null) {
            dv1Var.d(new k11(this, (byte) 5));
        }
    }

    @Override // defpackage.we2
    public final void a(r2 r2Var) {
        synchronized (d) {
            try {
                if (this.a == null) {
                    return;
                }
                ArrayList arrayList = new ArrayList();
                for (fv1 fv1Var : this.b) {
                    if (fv1Var.b == r2Var) {
                        arrayList.add(fv1Var);
                    }
                }
                this.b.removeAll(arrayList);
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    Activity activity = ((fv1) obj).a;
                    CopyOnWriteArrayList copyOnWriteArrayList = this.b;
                    if (!(copyOnWriteArrayList != null) || !copyOnWriteArrayList.isEmpty()) {
                        Iterator it = copyOnWriteArrayList.iterator();
                        while (true) {
                            if (it.hasNext()) {
                                if (((fv1) it.next()).a.equals(activity)) {
                                }
                            }
                        }
                    }
                    z70 z70Var = this.a;
                    if (z70Var != null) {
                        ((dv1) z70Var).b(activity);
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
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
    @Override // defpackage.we2
    public final void b(Context context, wa waVar, r2 r2Var) {
        Object next;
        w82 w82Var = null;
        Activity activity = context instanceof Activity ? (Activity) context : null;
        if (activity != null) {
            ReentrantLock reentrantLock = d;
            reentrantLock.lock();
            try {
                z70 z70Var = this.a;
                if (z70Var == null) {
                    r2Var.accept(new WindowLayoutInfo(y40.INSTANCE));
                    reentrantLock.unlock();
                    return;
                }
                boolean z = true;
                CopyOnWriteArrayList copyOnWriteArrayList = this.b;
                if ((copyOnWriteArrayList != null) != true || !copyOnWriteArrayList.isEmpty()) {
                    Iterator it = copyOnWriteArrayList.iterator();
                    do {
                        if (!it.hasNext()) {
                            z = false;
                            break;
                        }
                    } while (!((fv1) it.next()).a.equals(activity));
                } else {
                    z = false;
                    break;
                }
                fv1 fv1Var = new fv1(activity, waVar, r2Var);
                copyOnWriteArrayList.add(fv1Var);
                if (z) {
                    Iterator it2 = copyOnWriteArrayList.iterator();
                    do {
                        if (!it2.hasNext()) {
                            next = null;
                            break;
                        }
                        next = it2.next();
                    } while (!activity.equals(((fv1) next).a));
                    fv1 fv1Var2 = (fv1) next;
                    WindowLayoutInfo windowLayoutInfo = fv1Var2 != null ? fv1Var2.c : null;
                    if (windowLayoutInfo != null) {
                        fv1Var.c = windowLayoutInfo;
                        fv1Var.b.accept(windowLayoutInfo);
                    }
                } else {
                    dv1 dv1Var = (dv1) z70Var;
                    dv1.Companion.getClass();
                    IBinder iBinderA = bv1.a(activity);
                    if (iBinderA != null) {
                        dv1Var.c(iBinderA, activity);
                    } else {
                        activity.getWindow().getDecorView().addOnAttachStateChangeListener(new cv1(dv1Var, activity));
                    }
                }
                reentrantLock.unlock();
                w82Var = w82.INSTANCE;
            } catch (Throwable th) {
                reentrantLock.unlock();
                throw th;
            }
        }
        if (w82Var == null) {
            r2Var.accept(new WindowLayoutInfo(y40.INSTANCE));
        }
    }
}
