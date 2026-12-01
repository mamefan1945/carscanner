package defpackage;

import java.lang.reflect.InvocationTargetException;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final /* synthetic */ class fh extends of0 implements hf0 {
    public final /* synthetic */ byte g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ fh(int i, Object obj, Class cls, String str, String str2, int i2, byte b) {
        super(i, obj, cls, str, str2, i2);
        this.g = b;
    }

    @Override // defpackage.hf0
    public final Object c(Object obj, Object obj2, Object obj3) throws IllegalAccessException, InvocationTargetException {
        switch (this.g) {
            case 0:
                Function1<Object, w82> function1 = ((ih) this.receiver).onUndeliveredElement;
                function1.getClass();
                ah2.b(function1, obj2, (CoroutineContext) obj3);
                break;
            default:
                Object obj4 = ((ol) obj2).a;
                CoroutineContext coroutineContext = (CoroutineContext) obj3;
                Function1<Object, w82> function2 = ((ih) this.receiver).onUndeliveredElement;
                function2.getClass();
                if (obj4 instanceof nl) {
                    obj4 = null;
                }
                obj4.getClass();
                ah2.b(function2, obj4, coroutineContext);
                break;
        }
        return w82.INSTANCE;
    }
}
