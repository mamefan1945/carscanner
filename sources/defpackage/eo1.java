package defpackage;

import androidx.window.extensions.core.util.function.Predicate;
import androidx.window.extensions.embedding.ActivityRule;
import java.lang.reflect.Constructor;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class eo1 extends tq0 implements Function0 {
    public static final eo1 INSTANCE = new eo1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z = false;
        Constructor declaredConstructor = ActivityRule.Builder.class.getDeclaredConstructor(Predicate.class, Predicate.class);
        Method method = ActivityRule.Builder.class.getMethod("setTag", String.class);
        yj1 yj1Var = yj1.INSTANCE;
        declaredConstructor.getClass();
        yj1Var.getClass();
        if (Modifier.isPublic(declaredConstructor.getModifiers()) && b2.B(method) && method.getReturnType().equals(ActivityRule.Builder.class)) {
            z = true;
        }
        return Boolean.valueOf(z);
    }
}
