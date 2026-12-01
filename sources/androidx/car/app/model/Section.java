package androidx.car.app.model;

import androidx.car.app.model.Item;
import androidx.car.app.serialization.ListDelegate;
import androidx.car.app.serialization.ListDelegateImpl;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public abstract class Section<T extends Item> {
    private final ListDelegate<T> mItemsDelegate;
    private final CarText mNoItemsMessage;
    private final CarText mTitle;

    public Section(BaseBuilder<T, ?> baseBuilder) {
        this.mItemsDelegate = new ListDelegateImpl(Collections.unmodifiableList(baseBuilder.a));
        this.mTitle = baseBuilder.b;
        this.mNoItemsMessage = baseBuilder.c;
    }

    public boolean equals(Object obj) {
        if (obj == null || !(obj instanceof Section)) {
            return false;
        }
        Section section = (Section) obj;
        return Objects.equals(this.mItemsDelegate, section.mItemsDelegate) && Objects.equals(this.mTitle, section.mTitle) && Objects.equals(this.mNoItemsMessage, section.mNoItemsMessage);
    }

    public ListDelegate<T> getItemsDelegate() {
        return this.mItemsDelegate;
    }

    public CarText getNoItemsMessage() {
        return this.mNoItemsMessage;
    }

    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(this.mItemsDelegate, this.mTitle, this.mNoItemsMessage);
    }

    public String toString() {
        return "Section";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class BaseBuilder<T extends Item, B> {
        public List a = new ArrayList();
        public CarText b;
        public CarText c;

        /* JADX WARN: Multi-variable type inference failed */
        public B addItem(T t) {
            this.a.add(t);
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B clearItems() {
            this.a.clear();
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B setItems(List<T> list) {
            this.a = list;
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B setNoItemsMessage(CharSequence charSequence) {
            if (charSequence == null) {
                this.c = null;
                return this;
            }
            CarText carTextCreate = CarText.create(charSequence);
            zj.TEXT_ONLY.b(carTextCreate);
            this.c = carTextCreate;
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B setTitle(CharSequence charSequence) {
            if (charSequence == null) {
                this.b = null;
                return this;
            }
            CarText carTextCreate = CarText.create(charSequence);
            zj.TEXT_ONLY.b(carTextCreate);
            this.b = carTextCreate;
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B setNoItemsMessage(CarText carText) {
            if (carText != null) {
                zj.TEXT_ONLY.b(carText);
            }
            this.c = carText;
            return this;
        }

        /* JADX WARN: Multi-variable type inference failed */
        public B setTitle(CarText carText) {
            if (carText != null) {
                zj.TEXT_ONLY.b(carText);
            }
            this.b = carText;
            return this;
        }
    }

    public Section() {
        this.mItemsDelegate = new ListDelegateImpl(Collections.EMPTY_LIST);
        this.mTitle = null;
        this.mNoItemsMessage = null;
    }
}
