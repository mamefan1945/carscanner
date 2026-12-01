package com.bumptech.glide.load.resource.bitmap;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import com.bumptech.glide.Glide;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import defpackage.jj1;
import defpackage.p00;
import java.security.MessageDigest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DrawableTransformation implements Transformation<Drawable> {
    public final Transformation a;
    public final boolean b;

    public DrawableTransformation(Transformation<Bitmap> transformation, boolean z) {
        this.a = transformation;
        this.b = z;
    }

    @Override // com.bumptech.glide.load.Key
    public final boolean equals(Object obj) {
        if (obj instanceof DrawableTransformation) {
            return this.a.equals(((DrawableTransformation) obj).a);
        }
        return false;
    }

    @Override // com.bumptech.glide.load.Key
    public final int hashCode() {
        return this.a.hashCode();
    }

    @Override // com.bumptech.glide.load.Transformation
    public Resource<Drawable> transform(Context context, Resource<Drawable> resource, int i, int i2) {
        BitmapPool bitmapPool = Glide.get(context).getBitmapPool();
        Drawable drawable = (Drawable) resource.get();
        BitmapResource bitmapResourceA = p00.a(bitmapPool, drawable, i, i2);
        if (bitmapResourceA == null) {
            if (!this.b) {
                return resource;
            }
            jj1.g(drawable, "Unable to convert ", " to a Bitmap");
            return null;
        }
        Resource resourceTransform = this.a.transform(context, bitmapResourceA, i, i2);
        if (!resourceTransform.equals(bitmapResourceA)) {
            return LazyBitmapDrawableResource.obtain(context.getResources(), (Resource<Bitmap>) resourceTransform);
        }
        resourceTransform.recycle();
        return resource;
    }

    @Override // com.bumptech.glide.load.Key
    public void updateDiskCacheKey(MessageDigest messageDigest) {
        this.a.updateDiskCacheKey(messageDigest);
    }

    public Transformation<BitmapDrawable> asBitmapDrawable() {
        return this;
    }
}
