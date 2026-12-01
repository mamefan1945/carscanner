package defpackage;

import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.io.Serializable;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class je implements Continuation, rt, Serializable {
    public final Continuation a;

    public je(Continuation continuation) {
        this.a = continuation;
    }

    @Override // defpackage.rt
    public rt b() {
        Continuation continuation = this.a;
        if (continuation instanceof rt) {
            return (rt) continuation;
        }
        return null;
    }

    public Continuation e(Object obj, Continuation continuation) {
        throw new UnsupportedOperationException("create(Any?;Continuation) has not been overridden");
    }

    public Continuation i(Continuation continuation) {
        throw new UnsupportedOperationException("create(Continuation) has not been overridden");
    }

    public StackTraceElement j() {
        int iIntValue;
        String strC;
        Method method;
        Object objInvoke;
        Method method2;
        Object objInvoke2;
        fw fwVar = (fw) getClass().getAnnotation(fw.class);
        String str = null;
        if (fwVar == null || fwVar.v() < 1) {
            return null;
        }
        try {
            Field declaredField = getClass().getDeclaredField("label");
            declaredField.setAccessible(true);
            Object obj = declaredField.get(this);
            Integer num = obj instanceof Integer ? (Integer) obj : null;
            iIntValue = (num != null ? num.intValue() : 0) - 1;
        } catch (Exception unused) {
            iIntValue = -1;
        }
        int i = iIntValue >= 0 ? fwVar.l()[iIntValue] : -1;
        i11.INSTANCE.getClass();
        h11 h11Var = i11.b;
        h11 h11Var2 = i11.a;
        if (h11Var == null) {
            try {
                h11 h11Var3 = new h11(Class.class.getDeclaredMethod("getModule", null), getClass().getClassLoader().loadClass("java.lang.Module").getDeclaredMethod("getDescriptor", null), getClass().getClassLoader().loadClass("java.lang.module.ModuleDescriptor").getDeclaredMethod(AppMeasurementSdk.ConditionalUserProperty.NAME, null));
                i11.b = h11Var3;
                h11Var = h11Var3;
            } catch (Exception unused2) {
                i11.b = h11Var2;
                h11Var = h11Var2;
            }
        }
        if (h11Var != h11Var2 && (method = h11Var.getModuleMethod) != null && (objInvoke = method.invoke(getClass(), null)) != null && (method2 = h11Var.getDescriptorMethod) != null && (objInvoke2 = method2.invoke(objInvoke, null)) != null) {
            Method method3 = h11Var.nameMethod;
            Object objInvoke3 = method3 != null ? method3.invoke(objInvoke2, null) : null;
            if (objInvoke3 instanceof String) {
                str = (String) objInvoke3;
            }
        }
        if (str == null) {
            strC = fwVar.c();
        } else {
            strC = str + '/' + fwVar.c();
        }
        return new StackTraceElement(strC, fwVar.m(), fwVar.f(), i);
    }

    public Object k(Object obj) {
        d72.y(obj);
        return obj;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v4 */
    /* JADX WARN: Type inference failed for: r2v5 */
    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        ?? r2 = this;
        while (true) {
            je jeVar = (je) r2;
            Continuation continuation = jeVar.a;
            continuation.getClass();
            try {
                obj = jeVar.k(obj);
                if (obj == qt.COROUTINE_SUSPENDED) {
                    return;
                }
            } catch (Throwable th) {
                obj = new rl1(th);
            }
            jeVar.l();
            if (!(continuation instanceof je)) {
                continuation.resumeWith(obj);
                return;
            }
            r2 = continuation;
        }
    }

    public String toString() {
        StringBuilder sb = new StringBuilder("Continuation at ");
        Object objJ = j();
        if (objJ == null) {
            objJ = getClass().getName();
        }
        sb.append(objJ);
        return sb.toString();
    }

    public void l() {
    }
}
