package defpackage;

import androidx.lifecycle.ComputableLiveData;
import androidx.lifecycle.LiveData;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kq extends LiveData {
    public final /* synthetic */ ComputableLiveData l;

    public kq(ComputableLiveData computableLiveData) {
        this.l = computableLiveData;
    }

    @Override // androidx.lifecycle.LiveData
    public final void onActive() {
        ComputableLiveData computableLiveData = this.l;
        computableLiveData.a.execute(computableLiveData.refreshRunnable);
    }
}
