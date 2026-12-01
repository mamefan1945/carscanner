package com.bumptech.glide.manager;

import com.bumptech.glide.util.Util;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements ConnectivityMonitor.ConnectivityListener {
    public final /* synthetic */ i a;

    public d(i iVar) {
        this.a = iVar;
    }

    @Override // com.bumptech.glide.manager.ConnectivityMonitor.ConnectivityListener
    public final void a(boolean z) {
        ArrayList arrayList;
        Util.assertMainThread();
        synchronized (this.a) {
            arrayList = new ArrayList(this.a.b);
        }
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ((ConnectivityMonitor.ConnectivityListener) obj).a(z);
        }
    }
}
