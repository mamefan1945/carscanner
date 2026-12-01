package defpackage;

import android.content.ClipDescription;
import android.net.Uri;
import android.view.inputmethod.InputContentInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fl0 implements gl0 {
    public final InputContentInfo a;

    public fl0(Uri uri, ClipDescription clipDescription, Uri uri2) {
        this.a = new InputContentInfo(uri, clipDescription, uri2);
    }

    @Override // defpackage.gl0
    public final Uri b() {
        return this.a.getLinkUri();
    }

    @Override // defpackage.gl0
    public final Uri e() {
        return this.a.getContentUri();
    }

    @Override // defpackage.gl0
    public final void f() {
        this.a.requestPermission();
    }

    @Override // defpackage.gl0
    public final ClipDescription getDescription() {
        return this.a.getDescription();
    }

    @Override // defpackage.gl0
    public final Object i() {
        return this.a;
    }

    public fl0(Object obj) {
        this.a = (InputContentInfo) obj;
    }
}
