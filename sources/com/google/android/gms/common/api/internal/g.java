package com.google.android.gms.common.api.internal;

import com.google.android.gms.common.Feature;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.dk2;
import defpackage.yj2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends dk2 {
    public final yj2 zab;

    public g(yj2 yj2Var, TaskCompletionSource taskCompletionSource) {
        super(3, taskCompletionSource);
        this.zab = yj2Var;
    }

    @Override // defpackage.tj2
    public final Feature[] b(zabk zabkVar) {
        return this.zab.zaa.getRequiredFeatures();
    }

    @Override // defpackage.tj2
    public final boolean c(zabk zabkVar) {
        return this.zab.zaa.zaa();
    }

    @Override // defpackage.tj2
    public final int d(zabk zabkVar) {
        return this.zab.zaa.zab();
    }

    @Override // defpackage.dk2
    public final void e(zabk zabkVar) {
        yj2 yj2Var = this.zab;
        RegisterListenerMethod registerListenerMethod = yj2Var.zaa;
        registerListenerMethod.registerListener(zabkVar.zaf(), this.zaa);
        ListenerHolder.ListenerKey listenerKey = registerListenerMethod.getListenerKey();
        if (listenerKey != null) {
            zabkVar.zag().put(listenerKey, yj2Var);
        }
    }

    @Override // com.google.android.gms.common.api.internal.zai
    public final /* bridge */ /* synthetic */ void zaf(zaaa zaaaVar, boolean z) {
    }
}
