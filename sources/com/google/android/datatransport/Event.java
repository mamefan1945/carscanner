package com.google.android.datatransport;

import defpackage.hd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Event<T> {
    public static <T> Event<T> ofData(int i, T t, ProductData productData, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.DEFAULT, productData, eventContext);
    }

    public static <T> Event<T> ofTelemetry(int i, T t, ProductData productData, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.VERY_LOW, productData, eventContext);
    }

    public static <T> Event<T> ofUrgent(int i, T t, ProductData productData, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.HIGHEST, productData, eventContext);
    }

    public abstract Integer getCode();

    public abstract EventContext getEventContext();

    public abstract T getPayload();

    public abstract Priority getPriority();

    public abstract ProductData getProductData();

    public static <T> Event<T> ofData(int i, T t, ProductData productData) {
        return new hd(Integer.valueOf(i), t, Priority.DEFAULT, productData, null);
    }

    public static <T> Event<T> ofTelemetry(int i, T t, ProductData productData) {
        return new hd(Integer.valueOf(i), t, Priority.VERY_LOW, productData, null);
    }

    public static <T> Event<T> ofUrgent(int i, T t, ProductData productData) {
        return new hd(Integer.valueOf(i), t, Priority.HIGHEST, productData, null);
    }

    public static <T> Event<T> ofData(int i, T t, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.DEFAULT, null, eventContext);
    }

    public static <T> Event<T> ofTelemetry(int i, T t, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.VERY_LOW, null, eventContext);
    }

    public static <T> Event<T> ofUrgent(int i, T t, EventContext eventContext) {
        return new hd(Integer.valueOf(i), t, Priority.HIGHEST, null, eventContext);
    }

    public static <T> Event<T> ofData(int i, T t) {
        return new hd(Integer.valueOf(i), t, Priority.DEFAULT, null, null);
    }

    public static <T> Event<T> ofTelemetry(int i, T t) {
        return new hd(Integer.valueOf(i), t, Priority.VERY_LOW, null, null);
    }

    public static <T> Event<T> ofUrgent(int i, T t) {
        return new hd(Integer.valueOf(i), t, Priority.HIGHEST, null, null);
    }

    public static <T> Event<T> ofData(T t, ProductData productData, EventContext eventContext) {
        return new hd(null, t, Priority.DEFAULT, productData, eventContext);
    }

    public static <T> Event<T> ofTelemetry(T t, ProductData productData, EventContext eventContext) {
        return new hd(null, t, Priority.VERY_LOW, productData, eventContext);
    }

    public static <T> Event<T> ofUrgent(T t, ProductData productData, EventContext eventContext) {
        return new hd(null, t, Priority.HIGHEST, productData, eventContext);
    }

    public static <T> Event<T> ofData(T t, ProductData productData) {
        return new hd(null, t, Priority.DEFAULT, productData, null);
    }

    public static <T> Event<T> ofTelemetry(T t, ProductData productData) {
        return new hd(null, t, Priority.VERY_LOW, productData, null);
    }

    public static <T> Event<T> ofUrgent(T t, ProductData productData) {
        return new hd(null, t, Priority.HIGHEST, productData, null);
    }

    public static <T> Event<T> ofData(T t, EventContext eventContext) {
        return new hd(null, t, Priority.DEFAULT, null, eventContext);
    }

    public static <T> Event<T> ofTelemetry(T t, EventContext eventContext) {
        return new hd(null, t, Priority.VERY_LOW, null, eventContext);
    }

    public static <T> Event<T> ofUrgent(T t, EventContext eventContext) {
        return new hd(null, t, Priority.HIGHEST, null, eventContext);
    }

    public static <T> Event<T> ofData(T t) {
        return new hd(null, t, Priority.DEFAULT, null, null);
    }

    public static <T> Event<T> ofTelemetry(T t) {
        return new hd(null, t, Priority.VERY_LOW, null, null);
    }

    public static <T> Event<T> ofUrgent(T t) {
        return new hd(null, t, Priority.HIGHEST, null, null);
    }
}
