package defpackage;

import androidx.window.extensions.embedding.DividerAttributes;
import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class io1 extends tq0 implements Function0 {
    public static final io1 INSTANCE = new io1(0);

    /* JADX WARN: Code duplicated, block: B:23:0x00a2  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Class cls = Integer.TYPE;
        Constructor declaredConstructor = DividerAttributes.Builder.class.getDeclaredConstructor(cls);
        Constructor declaredConstructor2 = DividerAttributes.Builder.class.getDeclaredConstructor(DividerAttributes.class);
        Method method = DividerAttributes.Builder.class.getMethod("setWidthDp", cls);
        Class cls2 = Float.TYPE;
        Method method2 = DividerAttributes.Builder.class.getMethod("setPrimaryMinRatio", cls2);
        Method method3 = DividerAttributes.Builder.class.getMethod("setPrimaryMaxRatio", cls2);
        Method method4 = DividerAttributes.Builder.class.getMethod("setDividerColor", cls);
        yj1 yj1Var = yj1.INSTANCE;
        declaredConstructor.getClass();
        yj1Var.getClass();
        if (Modifier.isPublic(declaredConstructor.getModifiers())) {
            declaredConstructor2.getClass();
            z = Modifier.isPublic(declaredConstructor2.getModifiers()) && b2.B(method) && method.getReturnType().equals(DividerAttributes.Builder.class) && b2.B(method2) && method2.getReturnType().equals(DividerAttributes.Builder.class) && b2.B(method3) && method3.getReturnType().equals(DividerAttributes.Builder.class) && b2.B(method4) && method4.getReturnType().equals(DividerAttributes.Builder.class);
        }
        return Boolean.valueOf(z);
    }
}
