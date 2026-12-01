package defpackage;

import android.content.Context;
import androidx.window.extensions.core.util.function.Consumer;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class eq1 extends tq0 implements Function0 {
    public final /* synthetic */ fq1 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public eq1(fq1 fq1Var) {
        super(0);
        this.b = fq1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException, ClassNotFoundException {
        Class<?> clsLoadClass = this.b.a.loadClass("androidx.window.extensions.layout.WindowLayoutComponent");
        clsLoadClass.getClass();
        boolean z = false;
        Method method = clsLoadClass.getMethod("addWindowLayoutInfoListener", Context.class, Consumer.class);
        Method method2 = clsLoadClass.getMethod("removeWindowLayoutInfoListener", Consumer.class);
        if (b2.C(method, yj1.INSTANCE) && b2.B(method2)) {
            z = true;
        }
        return Boolean.valueOf(z);
    }
}
