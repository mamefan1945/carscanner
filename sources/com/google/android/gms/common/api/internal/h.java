package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.Feature;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.dk2;
import defpackage.yj2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends dk2 {
    public final ListenerHolder.ListenerKey zab;

    public h(ListenerHolder.ListenerKey listenerKey, TaskCompletionSource taskCompletionSource) {
        super(4, taskCompletionSource);
        this.zab = listenerKey;
    }

    @Override // defpackage.tj2
    public final Feature[] b(zabk zabkVar) {
        yj2 yj2Var = (yj2) zabkVar.zag().get(this.zab);
        if (yj2Var == null) {
            return null;
        }
        return yj2Var.zaa.getRequiredFeatures();
    }

    @Override // defpackage.tj2
    public final boolean c(zabk zabkVar) {
        yj2 yj2Var = (yj2) zabkVar.zag().get(this.zab);
        return yj2Var != null && yj2Var.zaa.zaa();
    }

    @Override // defpackage.tj2
    public final int d(zabk zabkVar) {
        yj2 yj2Var = (yj2) zabkVar.zag().get(this.zab);
        if (yj2Var != null) {
            return yj2Var.zaa.zab();
        }
        return -1;
    }

    @Override // defpackage.dk2
    public final void e(zabk zabkVar) {
        yj2 yj2Var = (yj2) zabkVar.zag().remove(this.zab);
        if (yj2Var == null) {
            this.zaa.trySetResult(Boolean.FALSE);
            return;
        }
        yj2Var.zab.unregisterListener(zabkVar.zaf(), this.zaa);
        yj2Var.zaa.clearListener();
    }

    @Override // com.google.android.gms.common.api.internal.zai
    public final /* bridge */ /* synthetic */ void zaf(zaaa zaaaVar, boolean z) {
    }
}
