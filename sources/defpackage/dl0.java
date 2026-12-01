package defpackage;

import android.os.Build;
import android.os.Bundle;
import android.view.inputmethod.InputConnection;
import android.view.inputmethod.InputConnectionWrapper;
import android.view.inputmethod.InputContentInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dl0 extends InputConnectionWrapper {
    public final /* synthetic */ o2 a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public dl0(InputConnection inputConnection, o2 o2Var) {
        super(inputConnection, false);
        this.a = o2Var;
    }

    @Override // android.view.inputmethod.InputConnectionWrapper, android.view.inputmethod.InputConnection
    public final boolean commitContent(InputContentInfo inputContentInfo, int i, Bundle bundle) {
        gv0 gv0Var = null;
        if (inputContentInfo != null && Build.VERSION.SDK_INT >= 25) {
            gv0Var = new gv0((Object) new fl0(inputContentInfo), (byte) 20);
        }
        if (this.a.c(gv0Var, i, bundle)) {
            return true;
        }
        return super.commitContent(inputContentInfo, i, bundle);
    }
}
