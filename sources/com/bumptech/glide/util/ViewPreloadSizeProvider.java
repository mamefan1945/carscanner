package com.bumptech.glide.util;

import android.view.View;
import com.bumptech.glide.ListPreloader;
import com.bumptech.glide.request.target.SizeReadyCallback;
import defpackage.wk1;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewPreloadSizeProvider<T> implements ListPreloader.PreloadSizeProvider<T>, SizeReadyCallback {
    public int[] a;
    public wk1 b;

    public ViewPreloadSizeProvider(View view) {
        wk1 wk1Var = new wk1(view, (byte) 1);
        this.b = wk1Var;
        wk1Var.getSize(this);
    }

    @Override // com.bumptech.glide.ListPreloader.PreloadSizeProvider
    public int[] getPreloadSize(T t, int i, int i2) {
        int[] iArr = this.a;
        if (iArr == null) {
            return null;
        }
        return Arrays.copyOf(iArr, iArr.length);
    }

    @Override // com.bumptech.glide.request.target.SizeReadyCallback
    public void onSizeReady(int i, int i2) {
        this.a = new int[]{i, i2};
        this.b = null;
    }

    public void setView(View view) {
        if (this.a == null && this.b == null) {
            wk1 wk1Var = new wk1(view, (byte) 1);
            this.b = wk1Var;
            wk1Var.getSize(this);
        }
    }

    public ViewPreloadSizeProvider() {
    }
}
