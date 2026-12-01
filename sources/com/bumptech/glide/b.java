package com.bumptech.glide;

import com.bumptech.glide.request.RequestOptions;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements Glide.RequestOptionsFactory {
    public final /* synthetic */ RequestOptions a;

    public b(RequestOptions requestOptions) {
        this.a = requestOptions;
    }

    @Override // com.bumptech.glide.Glide.RequestOptionsFactory
    public final RequestOptions build() {
        RequestOptions requestOptions = this.a;
        return requestOptions != null ? requestOptions : new RequestOptions();
    }
}
