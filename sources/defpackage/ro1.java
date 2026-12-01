package defpackage;

import androidx.window.extensions.core.util.function.Predicate;
import androidx.window.extensions.embedding.SplitAttributes;
import androidx.window.extensions.embedding.SplitPairRule;
import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ro1 extends tq0 implements Function0 {
    public static final ro1 INSTANCE = new ro1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z = false;
        Constructor declaredConstructor = SplitPairRule.Builder.class.getDeclaredConstructor(Predicate.class, Predicate.class, Predicate.class);
        Method method = SplitPairRule.Builder.class.getMethod("setDefaultSplitAttributes", SplitAttributes.class);
        Method method2 = SplitPairRule.Builder.class.getMethod("setTag", String.class);
        yj1 yj1Var = yj1.INSTANCE;
        declaredConstructor.getClass();
        yj1Var.getClass();
        if (Modifier.isPublic(declaredConstructor.getModifiers()) && b2.B(method) && method.getReturnType().equals(SplitPairRule.Builder.class) && b2.B(method2) && method2.getReturnType().equals(SplitPairRule.Builder.class)) {
            z = true;
        }
        return Boolean.valueOf(z);
    }
}
