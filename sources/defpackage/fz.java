package defpackage;

import android.content.Context;
import android.content.res.AssetFileDescriptor;
import com.bumptech.glide.load.model.DirectResourceLoader;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.load.model.ModelLoaderFactory;
import com.bumptech.glide.load.model.MultiModelLoaderFactory;
import com.bumptech.glide.load.model.ResourceUriLoader;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fz implements ModelLoaderFactory {
    public final /* synthetic */ byte a;
    public final Context b;

    public /* synthetic */ fz(Context context, byte b) {
        this.a = b;
        this.b = context;
    }

    @Override // com.bumptech.glide.load.model.ModelLoaderFactory
    public final ModelLoader build(MultiModelLoaderFactory multiModelLoaderFactory) {
        byte b = this.a;
        Context context = this.b;
        switch (b) {
            case 0:
                return new DirectResourceLoader(context, this);
            case 1:
                return new DirectResourceLoader(context, this);
            case 2:
                return new DirectResourceLoader(context, this);
            case 3:
                return new ResourceUriLoader(context, multiModelLoaderFactory.build(Integer.class, AssetFileDescriptor.class));
            default:
                return new ResourceUriLoader(context, multiModelLoaderFactory.build(Integer.class, InputStream.class));
        }
    }

    @Override // com.bumptech.glide.load.model.ModelLoaderFactory
    public final void teardown() {
        byte b = this.a;
    }

    private final void a() {
    }

    private final void b() {
    }

    private final void c() {
    }

    private final void d() {
    }

    private final void e() {
    }
}
