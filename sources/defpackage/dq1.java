package defpackage;

import android.app.Activity;
import android.graphics.Rect;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.Type;
import java.util.List;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dq1 extends tq0 implements Function0 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ fq1 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ dq1(fq1 fq1Var, byte b) {
        super(0);
        this.b = b;
        this.c = fq1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws NoSuchMethodException, ClassNotFoundException {
        byte b = this.b;
        Class<?> cls = Integer.TYPE;
        Class<?> clsD = null;
        fq1 fq1Var = this.c;
        boolean z = false;
        switch (b) {
            case 0:
                Class<?> clsLoadClass = fq1Var.a.loadClass("androidx.window.extensions.layout.DisplayFoldFeature");
                clsLoadClass.getClass();
                Method method = clsLoadClass.getMethod("getType", null);
                Method method2 = clsLoadClass.getMethod("hasProperty", cls);
                Method method3 = clsLoadClass.getMethod("hasProperties", int[].class);
                if (b2.C(method, yj1.INSTANCE) && b2.z(cls, method, cls) && b2.B(method2)) {
                    Class cls2 = Boolean.TYPE;
                    if (b2.z(cls2, method2, cls2) && b2.B(method3) && method3.getReturnType().equals(cls2)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            case 1:
                Class<?> clsLoadClass2 = fq1Var.a.loadClass("androidx.window.extensions.layout.FoldingFeature");
                clsLoadClass2.getClass();
                Method method4 = clsLoadClass2.getMethod("getBounds", null);
                Method method5 = clsLoadClass2.getMethod("getType", null);
                Method method6 = clsLoadClass2.getMethod("getState", null);
                yj1 yj1Var = yj1.INSTANCE;
                method4.getClass();
                ln lnVarA = pj1.a(Rect.class);
                yj1Var.getClass();
                if (method4.getReturnType().equals(d72.j(lnVarA)) && Modifier.isPublic(method4.getModifiers())) {
                    method5.getClass();
                    if (method5.getReturnType().equals(d72.j(pj1.a(cls))) && Modifier.isPublic(method5.getModifiers())) {
                        method6.getClass();
                        if (method6.getReturnType().equals(d72.j(pj1.a(cls))) && Modifier.isPublic(method6.getModifiers())) {
                            z = true;
                        }
                    }
                }
                return Boolean.valueOf(z);
            case 2:
                ClassLoader classLoader = fq1Var.a;
                Class<?> clsLoadClass3 = classLoader.loadClass("androidx.window.extensions.layout.WindowLayoutComponent");
                clsLoadClass3.getClass();
                Method method7 = clsLoadClass3.getMethod("getSupportedWindowFeatures", null);
                if (b2.C(method7, yj1.INSTANCE)) {
                    Class<?> clsLoadClass4 = classLoader.loadClass("androidx.window.extensions.layout.SupportedWindowFeatures");
                    if (b2.z(clsLoadClass4, method7, clsLoadClass4)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            case 3:
                try {
                    clsD = fq1Var.b.d();
                    break;
                } catch (ClassNotFoundException unused) {
                }
                if (clsD == null) {
                    return Boolean.FALSE;
                }
                Class<?> clsLoadClass5 = fq1Var.a.loadClass("androidx.window.extensions.layout.WindowLayoutComponent");
                clsLoadClass5.getClass();
                Method method8 = clsLoadClass5.getMethod("addWindowLayoutInfoListener", Activity.class, clsD);
                Method method9 = clsLoadClass5.getMethod("removeWindowLayoutInfoListener", clsD);
                if (b2.C(method8, yj1.INSTANCE) && b2.B(method9)) {
                    z = true;
                }
                return Boolean.valueOf(z);
            case 4:
                ClassLoader classLoader2 = fq1Var.a;
                Class<?> clsLoadClass6 = classLoader2.loadClass("androidx.window.extensions.layout.SupportedWindowFeatures");
                clsLoadClass6.getClass();
                Method method10 = clsLoadClass6.getMethod("getDisplayFoldFeatures", null);
                Type genericReturnType = method10.getGenericReturnType();
                genericReturnType.getClass();
                Type type = ((ParameterizedType) genericReturnType).getActualTypeArguments()[0];
                type.getClass();
                Class cls3 = (Class) type;
                yj1.INSTANCE.getClass();
                if (Modifier.isPublic(method10.getModifiers()) && method10.getReturnType().equals(List.class)) {
                    Class<?> clsLoadClass7 = classLoader2.loadClass("androidx.window.extensions.layout.DisplayFoldFeature");
                    clsLoadClass7.getClass();
                    if (cls3.equals(clsLoadClass7)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            default:
                Class<?> clsLoadClass8 = fq1Var.c.a.loadClass("androidx.window.extensions.WindowExtensions");
                clsLoadClass8.getClass();
                Method method11 = clsLoadClass8.getMethod("getWindowLayoutComponent", null);
                Class<?> clsLoadClass9 = fq1Var.a.loadClass("androidx.window.extensions.layout.WindowLayoutComponent");
                clsLoadClass9.getClass();
                if (b2.C(method11, yj1.INSTANCE) && method11.getReturnType().equals(clsLoadClass9)) {
                    z = true;
                }
                return Boolean.valueOf(z);
        }
    }
}
