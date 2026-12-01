package com.bumptech.glide.load.model;

import com.bumptech.glide.Registry;
import defpackage.fc1;
import defpackage.g11;
import defpackage.mg0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ModelLoaderRegistry {
    public final MultiModelLoaderFactory a;
    public final mg0 b;

    private ModelLoaderRegistry(MultiModelLoaderFactory multiModelLoaderFactory) {
        this.b = new mg0((byte) 1);
        this.a = multiModelLoaderFactory;
    }

    public synchronized <Model, Data> void append(Class<Model> cls, Class<Data> cls2, ModelLoaderFactory<? extends Model, ? extends Data> modelLoaderFactory) {
        this.a.a(cls, cls2, modelLoaderFactory);
        this.b.a.clear();
    }

    public synchronized <Model, Data> ModelLoader<Model, Data> build(Class<Model> cls, Class<Data> cls2) {
        return this.a.build(cls, cls2);
    }

    public synchronized List<Class<?>> getDataClasses(Class<?> cls) {
        return this.a.b(cls);
    }

    public <A> List<ModelLoader<A, ?>> getModelLoaders(A a) {
        List listUnmodifiableList;
        Class<?> cls = a.getClass();
        synchronized (this) {
            g11 g11Var = (g11) this.b.a.get(cls);
            listUnmodifiableList = g11Var == null ? null : g11Var.a;
            if (listUnmodifiableList == null) {
                listUnmodifiableList = Collections.unmodifiableList(this.a.build(cls));
                if (((g11) this.b.a.put(cls, new g11(listUnmodifiableList))) != null) {
                    throw new IllegalStateException("Already cached loaders for model: " + cls);
                }
            }
        }
        if (listUnmodifiableList.isEmpty()) {
            throw new Registry.NoModelLoaderAvailableException(a);
        }
        int size = listUnmodifiableList.size();
        List<ModelLoader<A, ?>> arrayList = Collections.EMPTY_LIST;
        boolean z = true;
        for (int i = 0; i < size; i++) {
            ModelLoader<A, ?> modelLoader = (ModelLoader) listUnmodifiableList.get(i);
            if (modelLoader.handles(a)) {
                if (z) {
                    arrayList = new ArrayList<>(size - i);
                    z = false;
                }
                arrayList.add(modelLoader);
            }
        }
        if (arrayList.isEmpty()) {
            throw new Registry.NoModelLoaderAvailableException(a, (List<ModelLoader<A, ?>>) listUnmodifiableList);
        }
        return arrayList;
    }

    public synchronized <Model, Data> void prepend(Class<Model> cls, Class<Data> cls2, ModelLoaderFactory<? extends Model, ? extends Data> modelLoaderFactory) {
        this.a.c(cls, cls2, modelLoaderFactory);
        this.b.a.clear();
    }

    public synchronized <Model, Data> void remove(Class<Model> cls, Class<Data> cls2) {
        ArrayList arrayListD = this.a.d(cls, cls2);
        int size = arrayListD.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayListD.get(i);
            i++;
            ((ModelLoaderFactory) obj).teardown();
        }
        this.b.a.clear();
    }

    public synchronized <Model, Data> void replace(Class<Model> cls, Class<Data> cls2, ModelLoaderFactory<? extends Model, ? extends Data> modelLoaderFactory) {
        ArrayList arrayListE = this.a.e(cls, cls2, modelLoaderFactory);
        int size = arrayListE.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayListE.get(i);
            i++;
            ((ModelLoaderFactory) obj).teardown();
        }
        this.b.a.clear();
    }

    public ModelLoaderRegistry(fc1 fc1Var) {
        this(new MultiModelLoaderFactory(fc1Var));
    }
}
