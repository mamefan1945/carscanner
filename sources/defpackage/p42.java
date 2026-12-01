package defpackage;

import androidx.lifecycle.MediatorLiveData;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class p42 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ MediatorLiveData b;

    public /* synthetic */ p42(MediatorLiveData mediatorLiveData, byte b) {
        this.a = b;
        this.b = mediatorLiveData;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.a;
        MediatorLiveData mediatorLiveData = this.b;
        switch (b) {
            case 0:
                mediatorLiveData.setValue(obj);
                break;
            default:
                mediatorLiveData.setValue(obj);
                break;
        }
        return w82.INSTANCE;
    }
}
