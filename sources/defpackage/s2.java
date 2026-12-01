package defpackage;

import androidx.window.embedding.ActivityEmbeddingController;
import androidx.window.embedding.OverlayController;
import androidx.window.embedding.SplitController;
import java.lang.reflect.Method;
import java.util.Arrays;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s2 extends tq0 implements Function0 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ s2(Object obj, Object obj2, byte b) {
        super(0);
        this.b = b;
        this.c = obj;
        this.d = obj2;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws NoSuchMethodException, ClassNotFoundException {
        byte b = this.b;
        boolean z = false;
        Object obj = this.d;
        Object obj2 = this.c;
        switch (b) {
            case 0:
                ((ActivityEmbeddingController) obj2).a.y((r2) obj);
                return w82.INSTANCE;
            case 1:
                ((OverlayController) obj2).a.c((r2) obj);
                return w82.INSTANCE;
            case 2:
                Method method = (Method) obj;
                String name = method.getName();
                Class<?>[] parameterTypes = method.getParameterTypes();
                Method method2 = ((Class) obj2).getMethod(name, (Class[]) Arrays.copyOf(parameterTypes, parameterTypes.length));
                if (b2.C(method2, yj1.INSTANCE)) {
                    Class<?> returnType = method.getReturnType();
                    if (b2.z(returnType, method2, returnType)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            case 3:
                Method method3 = obj2.getClass().getMethod("getWindowAreaComponent", null);
                if (b2.C(method3, yj1.INSTANCE)) {
                    Class<?> clsLoadClass = ((bq1) obj).a.loadClass("androidx.window.extensions.area.WindowAreaComponent");
                    if (b2.z(clsLoadClass, method3, clsLoadClass)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            case 4:
                ((SplitController) obj2).a.g((r2) obj);
                return w82.INSTANCE;
            default:
                ((we2) ((k11) obj2).b).a((r2) obj);
                return w82.INSTANCE;
        }
    }
}
