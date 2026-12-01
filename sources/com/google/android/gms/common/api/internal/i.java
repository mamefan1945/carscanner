package com.google.android.gms.common.api.internal;

import android.app.Dialog;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends zabr {
    public final /* synthetic */ Dialog a;
    public final /* synthetic */ j b;

    public i(j jVar, Dialog dialog) {
        this.a = dialog;
        this.b = jVar;
    }

    @Override // com.google.android.gms.common.api.internal.zabr
    public final void zaa() {
        zap zapVar = this.b.b;
        zapVar.zab.set(null);
        zapVar.zae();
        Dialog dialog = this.a;
        if (dialog.isShowing()) {
            dialog.dismiss();
        }
    }
}
