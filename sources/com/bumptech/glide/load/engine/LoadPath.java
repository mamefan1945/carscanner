package com.bumptech.glide.load.engine;

import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.data.DataRewinder;
import com.bumptech.glide.util.Preconditions;
import defpackage.fc1;
import defpackage.g9;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LoadPath<Data, ResourceType, Transcode> {
    public final Class a;
    public final fc1 b;
    public final List c;
    public final String d;

    public LoadPath(Class<Data> cls, Class<ResourceType> cls2, Class<Transcode> cls3, List<DecodePath<Data, ResourceType, Transcode>> list, fc1 fc1Var) {
        this.a = cls;
        this.b = fc1Var;
        this.c = (List) Preconditions.checkNotEmpty(list);
        this.d = "Failed LoadPath{" + cls.getSimpleName() + "->" + cls2.getSimpleName() + "->" + cls3.getSimpleName() + "}";
    }

    public final Resource a(int i, int i2, g9 g9Var, Options options, DataRewinder dataRewinder) {
        fc1 fc1Var = this.b;
        List list = (List) Preconditions.checkNotNull(fc1Var.b());
        try {
            List list2 = this.c;
            int size = list2.size();
            Resource resourceA = null;
            for (int i3 = 0; i3 < size; i3++) {
                try {
                    resourceA = ((DecodePath) list2.get(i3)).a(i, i2, g9Var, options, dataRewinder);
                } catch (GlideException e) {
                    list.add(e);
                }
                if (resourceA != null) {
                    break;
                }
            }
            if (resourceA == null) {
                throw new GlideException(this.d, new ArrayList(list));
            }
            fc1Var.a(list);
            return resourceA;
        } catch (Throwable th) {
            fc1Var.a(list);
            throw th;
        }
    }

    public Class<Data> getDataClass() {
        return this.a;
    }

    public final String toString() {
        return "LoadPath{decodePaths=" + Arrays.toString(this.c.toArray()) + '}';
    }
}
