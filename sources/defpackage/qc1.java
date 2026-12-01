package defpackage;

import java.lang.reflect.InvocationHandler;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class qc1 implements InvocationHandler {
    public final ln a;

    public qc1(ln lnVar) {
        this.a = lnVar;
    }

    public abstract boolean a(Object obj, Object obj2);

    @Override // java.lang.reflect.InvocationHandler
    public final Object invoke(Object obj, Method method, Object[] objArr) {
        obj.getClass();
        method.getClass();
        boolean zC = im0.c(method.getName(), "test");
        Class cls = Boolean.TYPE;
        if (zC && method.getReturnType().equals(cls) && objArr != null && objArr.length == 1) {
            Object obj2 = objArr[0];
            aj2.c(this.a, obj2);
            return Boolean.valueOf(a(obj, obj2));
        }
        if (im0.c(method.getName(), "equals") && method.getReturnType().equals(cls) && objArr != null && objArr.length == 1) {
            Object obj3 = objArr[0];
            obj3.getClass();
            return Boolean.valueOf(obj == obj3);
        }
        if (im0.c(method.getName(), "hashCode") && method.getReturnType().equals(Integer.TYPE) && objArr == null) {
            return Integer.valueOf(hashCode());
        }
        if (im0.c(method.getName(), "toString") && method.getReturnType().equals(String.class) && objArr == null) {
            return toString();
        }
        throw new UnsupportedOperationException("Unexpected method call object:" + obj + ", method: " + method + ", args: " + objArr);
    }
}
