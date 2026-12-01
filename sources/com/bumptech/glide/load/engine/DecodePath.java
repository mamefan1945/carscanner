package com.bumptech.glide.load.engine;

import android.util.Log;
import com.bumptech.glide.Registry;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.EncodeStrategy;
import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceDecoder;
import com.bumptech.glide.load.ResourceEncoder;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.data.DataRewinder;
import com.bumptech.glide.load.model.ModelLoader;
import com.bumptech.glide.load.resource.transcode.ResourceTranscoder;
import com.bumptech.glide.util.Preconditions;
import defpackage.bu0;
import defpackage.cl1;
import defpackage.fc1;
import defpackage.g9;
import defpackage.hw;
import defpackage.iw;
import defpackage.jw;
import defpackage.ow;
import defpackage.v20;
import defpackage.wv;
import java.io.IOException;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DecodePath<DataType, ResourceType, Transcode> {
    public final Class a;
    public final List b;
    public final ResourceTranscoder c;
    public final fc1 d;
    public final String e;

    public DecodePath(Class<DataType> cls, Class<ResourceType> cls2, Class<Transcode> cls3, List<? extends ResourceDecoder<DataType, ResourceType>> list, ResourceTranscoder<ResourceType, Transcode> resourceTranscoder, fc1 fc1Var) {
        this.a = cls;
        this.b = list;
        this.c = resourceTranscoder;
        this.d = fc1Var;
        this.e = "Failed DecodePath{" + cls.getSimpleName() + "->" + cls2.getSimpleName() + "->" + cls3.getSimpleName() + "}";
    }

    public final Resource a(int i, int i2, g9 g9Var, Options options, DataRewinder dataRewinder) {
        Resource<?> resourceTransform;
        Transformation transformation;
        EncodeStrategy encodeStrategy;
        ResourceEncoder resultEncoder;
        Resource resource;
        boolean z;
        Key wvVar;
        fc1 fc1Var = this.d;
        List list = (List) Preconditions.checkNotNull(fc1Var.b());
        try {
            Resource<?> resourceB = b(dataRewinder, i, i2, options, list);
            fc1Var.a(list);
            ow owVar = (ow) g9Var.c;
            DataSource dataSource = (DataSource) g9Var.b;
            hw hwVar = owVar.a;
            Class<?> cls = resourceB.get().getClass();
            if (dataSource != DataSource.RESOURCE_DISK_CACHE) {
                Transformation transformationC = hwVar.c(cls);
                transformation = transformationC;
                resourceTransform = transformationC.transform(owVar.h, resourceB, owVar.l, owVar.m);
            } else {
                resourceTransform = resourceB;
                transformation = null;
            }
            if (!resourceB.equals(resourceTransform)) {
                resourceB.recycle();
            }
            if (hwVar.c.getRegistry().isResourceEncoderAvailable(resourceTransform)) {
                resultEncoder = hwVar.c.getRegistry().getResultEncoder(resourceTransform);
                encodeStrategy = resultEncoder.getEncodeStrategy(owVar.o);
            } else {
                encodeStrategy = EncodeStrategy.NONE;
                resultEncoder = null;
            }
            Key key = owVar.x;
            ArrayList arrayListB = hwVar.b();
            int size = arrayListB.size();
            int i3 = 0;
            while (true) {
                if (i3 >= size) {
                    resource = null;
                    z = false;
                    break;
                }
                resource = null;
                if (((ModelLoader.LoadData) arrayListB.get(i3)).sourceKey.equals(key)) {
                    z = true;
                    break;
                }
                i3++;
            }
            if (owVar.n.isResourceCacheable(!z, dataSource, encodeStrategy)) {
                if (resultEncoder == null) {
                    throw new Registry.NoResultEncoderAvailableException(resourceTransform.get().getClass());
                }
                int i4 = iw.c[encodeStrategy.ordinal()];
                if (i4 == 1) {
                    wvVar = new wv(owVar.x, owVar.i);
                } else {
                    if (i4 != 2) {
                        v20.k(encodeStrategy, "Unknown strategy: ");
                        return resource;
                    }
                    wvVar = new cl1(hwVar.c.getArrayPool(), owVar.x, owVar.i, owVar.l, owVar.m, transformation, cls, owVar.o);
                }
                bu0 bu0Var = (bu0) Preconditions.checkNotNull((bu0) bu0.e.b());
                bu0Var.d = false;
                bu0Var.c = 1;
                bu0Var.b = resourceTransform;
                jw jwVar = owVar.f;
                jwVar.a = wvVar;
                jwVar.b = resultEncoder;
                jwVar.c = bu0Var;
                resourceTransform = bu0Var;
            }
            return this.c.transcode(resourceTransform, options);
        } catch (Throwable th) {
            fc1Var.a(list);
            throw th;
        }
    }

    public final Resource b(DataRewinder dataRewinder, int i, int i2, Options options, List list) throws GlideException {
        List list2 = this.b;
        int size = list2.size();
        Resource resourceDecode = null;
        for (int i3 = 0; i3 < size; i3++) {
            ResourceDecoder resourceDecoder = (ResourceDecoder) list2.get(i3);
            try {
                if (resourceDecoder.handles(dataRewinder.rewindAndGet(), options)) {
                    resourceDecode = resourceDecoder.decode(dataRewinder.rewindAndGet(), i, i2, options);
                }
            } catch (IOException | OutOfMemoryError | RuntimeException e) {
                if (Log.isLoggable("DecodePath", 2)) {
                    Log.v("DecodePath", "Failed to decode data for " + resourceDecoder, e);
                }
                list.add(e);
            }
            if (resourceDecode != null) {
                break;
            }
        }
        if (resourceDecode != null) {
            return resourceDecode;
        }
        throw new GlideException(this.e, new ArrayList(list));
    }

    public final String toString() {
        return "DecodePath{ dataClass=" + this.a + ", decoders=" + this.b + ", transcoder=" + this.c + '}';
    }
}
