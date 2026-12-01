package defpackage;

import androidx.window.extensions.embedding.AnimationBackground;
import androidx.window.extensions.embedding.SplitAttributes;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ho1 extends tq0 implements Function0 {
    public static final ho1 INSTANCE = new ho1(0);

    /* JADX WARN: Code duplicated, block: B:21:0x007f  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchFieldException, NoSuchMethodException {
        boolean z;
        Class cls = Integer.TYPE;
        Method method = AnimationBackground.class.getMethod("createColorBackground", cls);
        Field declaredField = AnimationBackground.class.getDeclaredField("ANIMATION_BACKGROUND_DEFAULT");
        Method method2 = AnimationBackground.ColorBackground.class.getMethod("getColor", null);
        Method method3 = SplitAttributes.class.getMethod("getAnimationBackground", null);
        Method method4 = SplitAttributes.Builder.class.getMethod("setAnimationBackground", AnimationBackground.class);
        if (b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(AnimationBackground.ColorBackground.class)) {
            declaredField.getClass();
            z = Modifier.isPublic(declaredField.getModifiers()) && b2.B(method2) && b2.z(cls, method2, cls) && b2.B(method3) && method3.getReturnType().equals(AnimationBackground.class) && b2.B(method4) && method4.getReturnType().equals(SplitAttributes.Builder.class);
        }
        return Boolean.valueOf(z);
    }
}
