package defpackage;

import androidx.window.extensions.embedding.SplitAttributes;
import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wo1 extends tq0 implements Function0 {
    public static final wo1 INSTANCE = new wo1(0);

    /* JADX WARN: Code duplicated, block: B:21:0x008c  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Class cls = Float.TYPE;
        Constructor declaredConstructor = SplitAttributes.SplitType.RatioSplitType.class.getDeclaredConstructor(cls);
        Method method = SplitAttributes.SplitType.RatioSplitType.class.getMethod("getRatio", null);
        Method method2 = SplitAttributes.SplitType.RatioSplitType.class.getMethod("splitEqually", null);
        Constructor declaredConstructor2 = SplitAttributes.SplitType.HingeSplitType.class.getDeclaredConstructor(SplitAttributes.SplitType.class);
        Method method3 = SplitAttributes.SplitType.HingeSplitType.class.getMethod("getFallbackSplitType", null);
        Constructor declaredConstructor3 = SplitAttributes.SplitType.ExpandContainersSplitType.class.getDeclaredConstructor(null);
        yj1 yj1Var = yj1.INSTANCE;
        declaredConstructor.getClass();
        yj1Var.getClass();
        if (Modifier.isPublic(declaredConstructor.getModifiers()) && b2.B(method) && b2.z(cls, method, cls)) {
            declaredConstructor2.getClass();
            if (Modifier.isPublic(declaredConstructor2.getModifiers()) && b2.B(method2) && method2.getReturnType().equals(SplitAttributes.SplitType.RatioSplitType.class) && b2.B(method3) && method3.getReturnType().equals(SplitAttributes.SplitType.class)) {
                declaredConstructor3.getClass();
                z = Modifier.isPublic(declaredConstructor3.getModifiers());
            }
        }
        return Boolean.valueOf(z);
    }
}
