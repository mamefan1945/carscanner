package defpackage;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.Observer;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xa0 extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ LiveData f;
    public final /* synthetic */ Observer g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ xa0(LiveData liveData, Observer observer, Continuation continuation, byte b) {
        super(2, continuation);
        this.e = b;
        this.f = liveData;
        this.g = observer;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Observer observer = this.g;
        LiveData liveData = this.f;
        switch (b) {
            case 0:
                return new xa0(liveData, (wa0) observer, continuation, (byte) 0);
            default:
                return new xa0(liveData, observer, continuation, (byte) 1);
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        CoroutineScope coroutineScope = (CoroutineScope) obj;
        Continuation continuation = (Continuation) obj2;
        switch (this.e) {
            case 0:
                break;
        }
        return ((xa0) e(coroutineScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        Observer observer = this.g;
        LiveData liveData = this.f;
        switch (b) {
            case 0:
                d72.y(obj);
                liveData.observeForever((wa0) observer);
                break;
            default:
                d72.y(obj);
                liveData.removeObserver(observer);
                break;
        }
        return w82.INSTANCE;
    }
}
