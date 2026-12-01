package defpackage;

import android.graphics.Bitmap;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.RequestManager;
import com.bumptech.glide.request.RequestListener;
import com.bumptech.glide.request.RequestOptions;
import java.io.File;
import java.net.URL;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rg0 extends RequestManager {
    @Override // com.bumptech.glide.RequestManager
    public final RequestManager addDefaultRequestListener(RequestListener requestListener) {
        return (rg0) super.addDefaultRequestListener(requestListener);
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestManager applyDefaultRequestOptions(RequestOptions requestOptions) {
        rg0 rg0Var;
        synchronized (this) {
            rg0Var = (rg0) super.applyDefaultRequestOptions(requestOptions);
        }
        return rg0Var;
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder as(Class cls) {
        return new qg0(this.glide, this, cls, this.context);
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder asBitmap() {
        return (qg0) super.asBitmap();
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder asDrawable() {
        return (qg0) super.asDrawable();
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder asFile() {
        return (qg0) super.asFile();
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder asGif() {
        return (qg0) super.asGif();
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestManager clearOnStop() {
        rg0 rg0Var;
        synchronized (this) {
            rg0Var = (rg0) super.clearOnStop();
        }
        return rg0Var;
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder download(Object obj) {
        return (qg0) super.download(obj);
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestBuilder downloadOnly() {
        return (qg0) super.downloadOnly();
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo24load(Bitmap bitmap) {
        return (qg0) super.mo24load(bitmap);
    }

    @Override // com.bumptech.glide.RequestManager
    public final RequestManager setDefaultRequestOptions(RequestOptions requestOptions) {
        rg0 rg0Var;
        synchronized (this) {
            rg0Var = (rg0) super.setDefaultRequestOptions(requestOptions);
        }
        return rg0Var;
    }

    @Override // com.bumptech.glide.RequestManager
    public final void setRequestOptions(RequestOptions requestOptions) {
        if (requestOptions instanceof pg0) {
            super.setRequestOptions(requestOptions);
        } else {
            super.setRequestOptions(new pg0().d(requestOptions));
        }
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo24load(Bitmap bitmap) {
        return (qg0) super.mo24load(bitmap);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo25load(Drawable drawable) {
        return (qg0) super.mo25load(drawable);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo25load(Drawable drawable) {
        return (qg0) super.mo25load(drawable);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo30load(String str) {
        return (qg0) super.mo30load(str);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo30load(String str) {
        return (qg0) super.mo30load(str);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo26load(Uri uri) {
        return (qg0) super.mo26load(uri);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo26load(Uri uri) {
        return (qg0) super.mo26load(uri);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo27load(File file) {
        return (qg0) super.mo27load(file);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo27load(File file) {
        return (qg0) super.mo27load(file);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo28load(Integer num) {
        return (qg0) super.mo28load(num);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo28load(Integer num) {
        return (qg0) super.mo28load(num);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo31load(URL url) {
        return (qg0) super.mo31load(url);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo31load(URL url) {
        return (qg0) super.mo31load(url);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo32load(byte[] bArr) {
        return (qg0) super.mo32load(bArr);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo32load(byte[] bArr) {
        return (qg0) super.mo32load(bArr);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final RequestBuilder mo29load(Object obj) {
        return (qg0) super.mo29load(obj);
    }

    @Override // com.bumptech.glide.RequestManager
    /* JADX INFO: renamed from: load */
    public final Object mo29load(Object obj) {
        return (qg0) super.mo29load(obj);
    }
}
