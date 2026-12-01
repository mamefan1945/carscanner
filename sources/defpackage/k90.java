package defpackage;

import android.view.View;
import android.view.ViewTreeObserver;
import com.bumptech.glide.util.Util;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k90 implements ViewTreeObserver.OnDrawListener {
    public final /* synthetic */ View a;
    public final /* synthetic */ l90 b;

    public k90(l90 l90Var, View view) {
        this.b = l90Var;
        this.a = view;
    }

    @Override // android.view.ViewTreeObserver.OnDrawListener
    public final void onDraw() {
        Util.postOnUiThread(new w23(this, this, (byte) 8, false));
    }
}
