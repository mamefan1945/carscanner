package defpackage;

import android.database.ContentObserver;
import android.net.Uri;
import android.os.Handler;
import androidx.emoji2.text.j;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qb0 extends ContentObserver {
    public final /* synthetic */ j a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public qb0(j jVar, Handler handler) {
        super(handler);
        this.a = jVar;
    }

    @Override // android.database.ContentObserver
    public final void onChange(boolean z, Uri uri) {
        this.a.c();
    }
}
