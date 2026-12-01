package defpackage;

import androidx.arch.core.util.Function;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MediatorLiveData;
import androidx.lifecycle.Observer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q42 implements Observer {
    public LiveData a;
    public final /* synthetic */ Function b;
    public final /* synthetic */ MediatorLiveData c;

    public q42(Function function, MediatorLiveData mediatorLiveData) {
        this.b = function;
        this.c = mediatorLiveData;
    }

    @Override // androidx.lifecycle.Observer
    public final void onChanged(Object obj) {
        LiveData liveData = (LiveData) this.b.apply(obj);
        LiveData liveData2 = this.a;
        if (liveData2 == liveData) {
            return;
        }
        MediatorLiveData mediatorLiveData = this.c;
        if (liveData2 != null) {
            mediatorLiveData.removeSource(liveData2);
        }
        this.a = liveData;
        if (liveData != null) {
            mediatorLiveData.addSource(liveData, new jd0(new p42(mediatorLiveData, (byte) 1), (byte) 1));
        }
    }
}
