package com.microsoft.maui.glide;

import android.content.Context;
import android.graphics.Bitmap;
import com.bumptech.glide.Glide;
import com.bumptech.glide.GlideBuilder;
import com.bumptech.glide.Registry;
import com.bumptech.glide.module.AppGlideModule;
import com.microsoft.maui.ImageLoaderCallback;
import com.microsoft.maui.PlatformLogger;
import defpackage.fb0;
import defpackage.ib0;
import defpackage.jb0;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MauiGlideModule extends AppGlideModule {
    public static final PlatformLogger a = new PlatformLogger("Glide");

    @Override // com.bumptech.glide.module.AppGlideModule
    public final void applyOptions(Context context, GlideBuilder glideBuilder) {
        if (a.isVerboseLoggable) {
            glideBuilder.setLogLevel(2);
        }
    }

    @Override // com.bumptech.glide.module.AppGlideModule
    public final boolean isManifestParsingEnabled() {
        return false;
    }

    @Override // com.bumptech.glide.module.LibraryGlideModule
    public final void registerComponents(Context context, Glide glide, Registry registry) {
        registry.prepend(fb0.class, fb0.class, new ib0((byte) 0));
        registry.prepend(fb0.class, Bitmap.class, new jb0());
        registry.prepend(InputStream.class, InputStream.class, new ib0((byte) 1));
        registry.prepend(ImageLoaderCallback.class, ImageLoaderCallback.class, new ib0((byte) 2));
    }
}
