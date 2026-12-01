package androidx.appcompat.widget;

import androidx.cursoradapter.widget.CursorAdapter;
import defpackage.jz1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements Runnable {
    public final /* synthetic */ SearchView a;

    public c(SearchView searchView) {
        this.a = searchView;
    }

    @Override // java.lang.Runnable
    public final void run() {
        CursorAdapter cursorAdapter = this.a.mSuggestionsAdapter;
        if (cursorAdapter instanceof jz1) {
            cursorAdapter.changeCursor(null);
        }
    }
}
