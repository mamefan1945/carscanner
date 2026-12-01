package defpackage;

import androidx.collection.SparseArrayCompat;
import androidx.lifecycle.ViewModel;
import androidx.loader.app.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ot0 extends ViewModel {
    public static final nt0 d = new nt0();
    public final SparseArrayCompat b = new SparseArrayCompat();
    public boolean c = false;

    @Override // androidx.lifecycle.ViewModel
    public final void onCleared() {
        super.onCleared();
        SparseArrayCompat sparseArrayCompat = this.b;
        int size = sparseArrayCompat.size();
        for (int i = 0; i < size; i++) {
            ((a) sparseArrayCompat.valueAt(i)).d(true);
        }
        sparseArrayCompat.clear();
    }
}
