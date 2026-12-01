package defpackage;

import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.SavedStateHandle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hq1 extends MutableLiveData {
    public String l;
    public SavedStateHandle m;

    @Override // androidx.lifecycle.MutableLiveData, androidx.lifecycle.LiveData
    public final void setValue(Object obj) {
        iq1 iq1Var;
        SavedStateHandle savedStateHandle = this.m;
        if (savedStateHandle != null && (iq1Var = savedStateHandle.b) != null) {
            iq1Var.b(this.l, obj);
        }
        super.setValue(obj);
    }
}
