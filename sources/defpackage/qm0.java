package defpackage;

import androidx.room.InvalidationTracker;
import androidx.room.o;
import java.util.List;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class qm0 extends of0 implements Function1 {
    public final /* synthetic */ byte g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ qm0(int i, Object obj, Class cls, String str, String str2, int i2, byte b) {
        super(i, obj, cls, str, str2, i2);
        this.g = b;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        Set<String> setA;
        switch (this.g) {
            case 0:
                Set set = (Set) obj;
                set.getClass();
                InvalidationTracker invalidationTracker = (InvalidationTracker) this.receiver;
                InvalidationTracker.Companion companion = InvalidationTracker.Companion;
                ReentrantLock reentrantLock = invalidationTracker.e;
                reentrantLock.lock();
                try {
                    List<o> listX = uo.X(invalidationTracker.d.values());
                    reentrantLock.unlock();
                    for (o oVar : listX) {
                        oVar.getClass();
                        int[] iArr = oVar.b;
                        int length = iArr.length;
                        if (length != 0) {
                            int i = 0;
                            if (length != 1) {
                                gt1 gt1Var = new gt1();
                                int length2 = iArr.length;
                                int i2 = 0;
                                while (i < length2) {
                                    int i3 = i2 + 1;
                                    if (set.contains(Integer.valueOf(iArr[i]))) {
                                        gt1Var.add(oVar.c[i2]);
                                    }
                                    i++;
                                    i2 = i3;
                                }
                                setA = gw.a(gt1Var);
                            } else {
                                setA = set.contains(Integer.valueOf(iArr[0])) ? oVar.d : b50.INSTANCE;
                            }
                        } else {
                            setA = b50.INSTANCE;
                        }
                        if (!setA.isEmpty()) {
                            oVar.a.onInvalidated(setA);
                        }
                    }
                    return w82.INSTANCE;
                } catch (Throwable th) {
                    reentrantLock.unlock();
                    throw th;
                }
            case 1:
                ((jn0) this.receiver).n((Throwable) obj);
                return w82.INSTANCE;
            default:
                return ((sx) this.receiver).w((Continuation) obj);
        }
    }
}
