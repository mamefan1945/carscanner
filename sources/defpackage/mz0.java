package defpackage;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.Observer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mz0 implements Observer {
    public final LiveData a;
    public final Observer b;
    public int c = -1;

    public mz0(LiveData liveData, Observer observer) {
        this.a = liveData;
        this.b = observer;
    }

    @Override // androidx.lifecycle.Observer
    public final void onChanged(Object obj) {
        int i = this.c;
        int i2 = this.a.g;
        if (i != i2) {
            this.c = i2;
            this.b.onChanged(obj);
        }
    }
}
