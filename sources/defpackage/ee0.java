package defpackage;

import androidx.fragment.app.Fragment;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.math.BigInteger;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ee0 extends tq0 implements Function0 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ Object c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ ee0(Object obj, byte b) {
        super(0);
        this.b = b;
        this.c = obj;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws NoSuchMethodException, ClassNotFoundException {
        byte b = this.b;
        Object obj = this.c;
        switch (b) {
            case 0:
                return ((Fragment) obj).getDefaultViewModelCreationExtras();
            case 1:
                ClassLoader classLoader = ((cq1) obj).a;
                Class<?> clsLoadClass = classLoader.loadClass("androidx.window.extensions.WindowExtensionsProvider");
                clsLoadClass.getClass();
                Method declaredMethod = clsLoadClass.getDeclaredMethod("getWindowExtensions", null);
                Class<?> clsLoadClass2 = classLoader.loadClass("androidx.window.extensions.WindowExtensions");
                clsLoadClass2.getClass();
                yj1 yj1Var = yj1.INSTANCE;
                declaredMethod.getClass();
                yj1Var.getClass();
                return Boolean.valueOf(declaredMethod.getReturnType().equals(clsLoadClass2) && Modifier.isPublic(declaredMethod.getModifiers()));
            default:
                ra2 ra2Var = (ra2) obj;
                return BigInteger.valueOf(ra2Var.a).shiftLeft(32).or(BigInteger.valueOf(ra2Var.b)).shiftLeft(32).or(BigInteger.valueOf(ra2Var.c));
        }
    }
}
