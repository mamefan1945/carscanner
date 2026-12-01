package defpackage;

import java.lang.reflect.InvocationHandler;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fs implements InvocationHandler {
    public final ln a;
    public final Function1 b;

    public fs(ln lnVar, Function1 function1) {
        this.a = lnVar;
        this.b = function1;
    }

    @Override // java.lang.reflect.InvocationHandler
    public final Object invoke(Object obj, Method method, Object[] objArr) {
        obj.getClass();
        method.getClass();
        boolean zC = im0.c(method.getName(), "accept");
        Function1 function1 = this.b;
        if (zC && objArr != null && objArr.length == 1) {
            Object obj2 = objArr[0];
            aj2.c(this.a, obj2);
            function1.invoke(obj2);
            return w82.INSTANCE;
        }
        if (im0.c(method.getName(), "equals") && method.getReturnType().equals(Boolean.TYPE) && objArr != null && objArr.length == 1) {
            return Boolean.valueOf(obj == objArr[0]);
        }
        if (im0.c(method.getName(), "hashCode") && method.getReturnType().equals(Integer.TYPE) && objArr == null) {
            return Integer.valueOf(function1.hashCode());
        }
        if (im0.c(method.getName(), "toString") && method.getReturnType().equals(String.class) && objArr == null) {
            return function1.toString();
        }
        throw new UnsupportedOperationException("Unexpected method call object:" + obj + ", method: " + method + ", args: " + objArr);
    }
}
