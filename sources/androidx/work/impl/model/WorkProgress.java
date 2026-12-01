package androidx.work.impl.model;

import androidx.work.Data;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkProgress {
    public final String a;
    public final Data b;

    public WorkProgress(String str, Data data) {
        str.getClass();
        data.getClass();
        this.a = str;
        this.b = data;
    }

    public final Data getProgress() {
        return this.b;
    }

    public final String getWorkSpecId() {
        return this.a;
    }
}
