package defpackage;

import android.database.ContentObserver;
import android.os.Handler;
import androidx.cursoradapter.widget.CursorAdapter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yt extends ContentObserver {
    public final /* synthetic */ CursorAdapter a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public yt(CursorAdapter cursorAdapter) {
        super(new Handler());
        this.a = cursorAdapter;
    }

    @Override // android.database.ContentObserver
    public final boolean deliverSelfNotifications() {
        return true;
    }

    @Override // android.database.ContentObserver
    public final void onChange(boolean z) {
        this.a.onContentChanged();
    }
}
