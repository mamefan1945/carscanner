package com.bumptech.glide.module;

import android.content.Context;
import com.bumptech.glide.Glide;
import com.bumptech.glide.GlideBuilder;
import com.bumptech.glide.Registry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public interface GlideModule extends RegistersComponents, AppliesOptions {
    /* synthetic */ void applyOptions(Context context, GlideBuilder glideBuilder);

    /* synthetic */ void registerComponents(Context context, Glide glide, Registry registry);
}
