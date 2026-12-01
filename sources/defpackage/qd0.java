package defpackage;

import androidx.viewpager2.adapter.c;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qd0 extends od0 {
    public final /* synthetic */ c a;

    public qd0(c cVar) {
        this.a = cVar;
    }

    @Override // defpackage.od0, androidx.recyclerview.widget.RecyclerView.AdapterDataObserver
    public final void onChanged() {
        this.a.b(true);
    }
}
