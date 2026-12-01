package defpackage;

import android.app.Activity;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Proxy;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hs {
    public final ClassLoader a;

    public /* synthetic */ hs(ClassLoader classLoader) {
        this.a = classLoader;
    }

    public Object a(ln lnVar, ln lnVar2, Function2 function2) throws ClassNotFoundException {
        rc1 rc1Var = new rc1(lnVar, lnVar2, function2);
        ClassLoader classLoader = this.a;
        Class<?> clsLoadClass = classLoader.loadClass("java.util.function.Predicate");
        clsLoadClass.getClass();
        Object objNewProxyInstance = Proxy.newProxyInstance(classLoader, new Class[]{clsLoadClass}, rc1Var);
        objNewProxyInstance.getClass();
        return objNewProxyInstance;
    }

    public Object b(ln lnVar, Function1 function1) throws ClassNotFoundException {
        sc1 sc1Var = new sc1(lnVar, function1);
        ClassLoader classLoader = this.a;
        Class<?> clsLoadClass = classLoader.loadClass("java.util.function.Predicate");
        clsLoadClass.getClass();
        Object objNewProxyInstance = Proxy.newProxyInstance(classLoader, new Class[]{clsLoadClass}, sc1Var);
        objNewProxyInstance.getClass();
        return objNewProxyInstance;
    }

    public gs c(Object obj, ln lnVar, Activity activity, h80 h80Var) throws IllegalAccessException, InvocationTargetException {
        Object objNewProxyInstance = Proxy.newProxyInstance(this.a, new Class[]{d()}, new fs(lnVar, h80Var));
        objNewProxyInstance.getClass();
        obj.getClass().getMethod("addWindowLayoutInfoListener", Activity.class, d()).invoke(obj, activity, objNewProxyInstance);
        return new gs(obj.getClass().getMethod("removeWindowLayoutInfoListener", d()), obj, objNewProxyInstance);
    }

    public Class d() throws ClassNotFoundException {
        Class<?> clsLoadClass = this.a.loadClass("java.util.function.Consumer");
        clsLoadClass.getClass();
        return clsLoadClass;
    }
}
