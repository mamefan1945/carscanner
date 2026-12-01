package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import androidx.window.extensions.embedding.ActivityStack;
import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class go1 extends tq0 implements Function0 {
    public static final go1 INSTANCE = new go1(0);

    /* JADX WARN: Code duplicated, block: B:17:0x0069  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchFieldException, NoSuchMethodException {
        boolean z;
        Method method = ActivityStack.Token.class.getMethod("toBundle", null);
        Method method2 = ActivityStack.Token.class.getMethod("readFromBundle", Bundle.class);
        Method method3 = ActivityStack.Token.class.getMethod("createFromBinder", IBinder.class);
        Field declaredField = ActivityStack.Token.class.getDeclaredField("INVALID_ACTIVITY_STACK_TOKEN");
        if (b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(Bundle.class) && b2.B(method2) && method2.getReturnType().equals(ActivityStack.Token.class) && b2.B(method3) && method3.getReturnType().equals(ActivityStack.Token.class)) {
            declaredField.getClass();
            z = Modifier.isPublic(declaredField.getModifiers());
        }
        return Boolean.valueOf(z);
    }
}
